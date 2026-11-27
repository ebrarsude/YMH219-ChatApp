using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using YMH219_ChatApp.Ortak;

namespace YMH219_ChatApp.Istemci
{
    /// <summary>
    /// Sunucuya TcpClient ile bağlanan, kullanıcı adıyla sohbete katılan ve mesaj alıp gönderen sınıf.
    /// Gelen mesajlar arka planda dinlenir; olaylar arka plan iş parçacığından tetiklenir.
    /// </summary>
    public sealed class SohbetIstemcisi
    {
        private MesajKanali? kanal;
        private volatile bool kesmeIstendi;

        /// <summary>Genel, özel ve bilgi mesajları (katılım onayı dahil).</summary>
        public event EventHandler<Mesaj>? MesajAlindi;

        public event EventHandler<IReadOnlyList<string>>? KullanicilarDegisti;

        public event EventHandler<BaglantiKesildiEventArgs>? BaglantiKesildi;

        public bool Bagli
        {
            get { return kanal != null; }
        }

        public string KullaniciAdi { get; private set; } = "";

        /// <summary>
        /// Sunucuya bağlanır ve sohbete katılır. Başarısız olursa nedenini açıklayan
        /// BaglantiHatasiException fırlatır.
        /// </summary>
        public async Task BaglanAsync(string sunucuAdresi, int port, string kullaniciAdi)
        {
            if (Bagli)
                throw new InvalidOperationException("Zaten bağlısınız.");

            string ad = kullaniciAdi.Trim();
            string? adHatasi = KullaniciAdiKurali.Denetle(ad);
            if (adHatasi != null)
                throw new BaglantiHatasiException(adHatasi);

            if (sunucuAdresi.Trim().Length == 0)
                throw new BaglantiHatasiException("Sunucu adresini yazın (aynı bilgisayar için 127.0.0.1).");

            TcpClient tcp = new TcpClient();
            try
            {
                Task baglanma = tcp.ConnectAsync(sunucuAdresi.Trim(), port);
                if (await Task.WhenAny(baglanma, Task.Delay(ProtokolSabitleri.ZamanAsimi)).ConfigureAwait(false) != baglanma)
                    throw new BaglantiHatasiException("Sunucu " + ProtokolSabitleri.ZamanAsimi.TotalSeconds + " saniye içinde yanıt vermedi.");

                await baglanma.ConfigureAwait(false);
            }
            catch (SocketException ex)
            {
                tcp.Close();
                throw new BaglantiHatasiException(
                    "Sunucuya bağlanılamadı: " + ex.Message +
                    "\nSunucunun çalıştığını, adres ve port bilgisinin doğru olduğunu denetleyin.", ex);
            }
            catch (BaglantiHatasiException)
            {
                tcp.Close();
                throw;
            }

            MesajKanali yeniKanal = new MesajKanali(tcp);
            try
            {
                await yeniKanal.GonderAsync(Mesaj.KatilmaIstegi(ad)).ConfigureAwait(false);

                Task<Mesaj?> yanitBekleme = yeniKanal.AlAsync();
                if (await Task.WhenAny(yanitBekleme, Task.Delay(ProtokolSabitleri.ZamanAsimi)).ConfigureAwait(false) != yanitBekleme)
                    throw new BaglantiHatasiException("Sunucu katılma isteğine yanıt vermedi.");

                Mesaj? yanit = await yanitBekleme.ConfigureAwait(false);
                if (yanit == null)
                    throw new BaglantiHatasiException("Sunucu bağlantıyı kapattı.");
                if (yanit.Tur == MesajTuru.KatilimRed)
                    throw new BaglantiHatasiException(yanit.Metin);
                if (yanit.Tur != MesajTuru.KatilimOnay)
                    throw new BaglantiHatasiException("Sunucudan beklenmeyen bir yanıt geldi.");

                KullaniciAdi = ad;
                kesmeIstendi = false;
                kanal = yeniKanal;
                MesajAlindi?.Invoke(this, yanit);
                _ = DinleAsync(yeniKanal);
            }
            catch (BaglantiHatasiException)
            {
                yeniKanal.Kapat();
                throw;
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException || ex is GecersizMesajException)
            {
                yeniKanal.Kapat();
                throw new BaglantiHatasiException("Sunucuyla iletişim kurulamadı: " + ex.Message, ex);
            }
        }

        public Task GenelMesajGonderAsync(string metin)
        {
            return GonderAsync(Mesaj.GenelMesaj(KullaniciAdi, metin));
        }

        public Task OzelMesajGonderAsync(string alici, string metin)
        {
            return GonderAsync(Mesaj.OzelMesaj(KullaniciAdi, alici, metin));
        }

        /// <summary>Sunucuya ayrıldığını bildirir ve bağlantıyı kapatır.</summary>
        public async Task BaglantiyiKesAsync()
        {
            MesajKanali? mevcut = kanal;
            if (mevcut == null)
                return;

            kesmeIstendi = true;
            try
            {
                await mevcut.GonderAsync(new Mesaj { Tur = MesajTuru.Ayril, Gonderen = KullaniciAdi, Zaman = DateTime.Now }).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException || ex is InvalidOperationException)
            {
                // Bağlantı zaten kopmuş; kapatmak yeterli.
            }

            mevcut.Kapat();
        }

        private async Task GonderAsync(Mesaj mesaj)
        {
            MesajKanali? mevcut = kanal;
            if (mevcut == null)
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");

            mesaj.Metin = mesaj.Metin.Trim();
            if (mesaj.Metin.Length == 0)
                return;
            if (mesaj.Metin.Length > ProtokolSabitleri.AzamiMesajUzunlugu)
                throw new ArgumentException("Mesaj en fazla " + ProtokolSabitleri.AzamiMesajUzunlugu + " karakter olabilir.");

            try
            {
                await mevcut.GonderAsync(mesaj).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
            {
                mevcut.Kapat();
                throw new IOException("Mesaj gönderilemedi; sunucuyla bağlantı koptu.", ex);
            }
        }

        /// <summary>Bağlantı kapanana kadar sunucudan gelen mesajları okur.</summary>
        private async Task DinleAsync(MesajKanali dinlenen)
        {
            string neden = "Sunucuyla bağlantı koptu.";
            try
            {
                while (true)
                {
                    Mesaj? mesaj = await dinlenen.AlAsync().ConfigureAwait(false);
                    if (mesaj == null)
                    {
                        neden = "Sunucu bağlantıyı kapattı.";
                        break;
                    }

                    if (mesaj.Tur == MesajTuru.KullaniciListesi)
                        KullanicilarDegisti?.Invoke(this, mesaj.Kullanicilar);
                    else
                        MesajAlindi?.Invoke(this, mesaj);
                }
            }
            catch (GecersizMesajException)
            {
                neden = "Sunucudan geçersiz veri geldi; bağlantı kapatıldı.";
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException)
            {
                // Bağlantı koptu ya da kullanıcı bağlantıyı kesti.
            }
            finally
            {
                dinlenen.Kapat();

                // Yalnızca hâlâ bu kanal kullanılıyorsa bağlantı "yok" olarak işaretlenir.
                System.Threading.Interlocked.CompareExchange(ref kanal, null, dinlenen);
                bool kullaniciIstedi = kesmeIstendi;
                BaglantiKesildi?.Invoke(this, new BaglantiKesildiEventArgs(kullaniciIstedi,
                    kullaniciIstedi ? "Bağlantıyı kestiniz." : neden));
            }
        }
    }
}
