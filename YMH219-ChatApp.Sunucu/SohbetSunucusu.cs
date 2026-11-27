using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using YMH219_ChatApp.Ortak;

namespace YMH219_ChatApp.Sunucu
{
    /// <summary>
    /// TcpListener ile bağlantı kabul eden sohbet sunucusu. Her istemci ayrı bir async döngüde dinlenir;
    /// genel mesajlar herkese, özel mesajlar yalnızca alıcıya (ve gönderene) iletilir.
    /// Olaylar arka plan iş parçacıklarından tetiklenir; arayüz bunları kendi iş parçacığına taşımalıdır.
    /// </summary>
    public sealed class SohbetSunucusu
    {
        private readonly object kilit = new object();
        private readonly List<BagliIstemci> istemciler = new List<BagliIstemci>();
        private TcpListener? dinleyici;
        private int sonId;
        private int toplamMesaj;

        public event EventHandler<BagliIstemci>? IstemciKatildi;

        public event EventHandler<BagliIstemci>? IstemciAyrildi;

        /// <summary>Bir genel veya özel mesaj iletildi.</summary>
        public event EventHandler<Mesaj>? MesajIletildi;

        public event EventHandler<GunlukKaydi>? GunlugeYazildi;

        public bool Calisiyor { get; private set; }

        public int Port { get; private set; }

        public DateTime? BaslamaZamani { get; private set; }

        public int ToplamMesajSayisi
        {
            get { return Volatile.Read(ref toplamMesaj); }
        }

        /// <summary>Bağlı istemcilerin o anki kopyası.</summary>
        public List<BagliIstemci> Istemciler()
        {
            lock (kilit)
                return istemciler.ToList();
        }

        /// <summary>
        /// Verilen adres ve portta dinlemeye başlar. Port kullanılıyorsa SocketException fırlatır.
        /// </summary>
        public void Baslat(IPAddress adres, int port)
        {
            if (Calisiyor)
                throw new InvalidOperationException("Sunucu zaten çalışıyor.");

            TcpListener yeniDinleyici = new TcpListener(adres, port);
            yeniDinleyici.Start();

            dinleyici = yeniDinleyici;
            Port = ((IPEndPoint)yeniDinleyici.LocalEndpoint).Port;
            BaslamaZamani = DateTime.Now;
            Interlocked.Exchange(ref toplamMesaj, 0);
            Calisiyor = true;

            Gunluk(GunlukTuru.Bilgi, "Sunucu başladı: " + adres + ":" + Port);
            _ = BaglantilariKabulEtAsync(yeniDinleyici);
        }

        /// <summary>Sunucuyu durdurur: bağlı herkese haber verir ve bağlantıları kapatır.</summary>
        public async Task DurdurAsync()
        {
            if (!Calisiyor)
                return;

            Calisiyor = false;
            dinleyici?.Stop();
            dinleyici = null;

            foreach (BagliIstemci istemci in Istemciler())
            {
                istemci.CikarilmaNedeni = "sunucu kapandığı için ayrıldı";
                await GuvenliGonderAsync(istemci, Mesaj.BilgiMesaji("Sunucu kapatıldı.")).ConfigureAwait(false);
                istemci.Kanal.Kapat();
            }

            BaslamaZamani = null;
            Gunluk(GunlukTuru.Bilgi, "Sunucu durduruldu.");
        }

        /// <summary>Bir istemciyi sohbetten çıkarır.</summary>
        public async Task<bool> IstemciyiCikarAsync(int id)
        {
            BagliIstemci? istemci = Istemciler().FirstOrDefault(i => i.Id == id);
            if (istemci == null)
                return false;

            istemci.CikarilmaNedeni = "sunucu tarafından çıkarıldı";
            await GuvenliGonderAsync(istemci, Mesaj.BilgiMesaji("Sunucu tarafından sohbetten çıkarıldınız.")).ConfigureAwait(false);
            istemci.Kanal.Kapat();
            return true;
        }

        /// <summary>Bütün istemcilere sunucu duyurusu gönderir.</summary>
        public async Task DuyuruGonderAsync(string metin)
        {
            string temiz = metin.Trim();
            if (!Calisiyor || temiz.Length == 0)
                return;

            await HerkeseGonderAsync(Mesaj.BilgiMesaji("Duyuru: " + temiz)).ConfigureAwait(false);
            Gunluk(GunlukTuru.Mesaj, "Duyuru gönderildi: " + temiz);
        }

        // ------------------------------------------------------------------

        private async Task BaglantilariKabulEtAsync(TcpListener kabulEden)
        {
            while (true)
            {
                TcpClient yeniBaglanti;
                try
                {
                    yeniBaglanti = await kabulEden.AcceptTcpClientAsync().ConfigureAwait(false);
                }
                catch (Exception ex) when (ex is ObjectDisposedException || ex is SocketException || ex is InvalidOperationException)
                {
                    // Dinleyici durduruldu.
                    break;
                }

                _ = IstemciyleIlgilenAsync(yeniBaglanti);
            }
        }

        private async Task IstemciyleIlgilenAsync(TcpClient tcp)
        {
            MesajKanali kanal = new MesajKanali(tcp);
            string adres = kanal.UzakAdres;
            BagliIstemci? istemci = null;

            try
            {
                istemci = await KatilimiIsleAsync(kanal, adres).ConfigureAwait(false);
                if (istemci == null)
                    return;

                while (true)
                {
                    Mesaj? gelen = await kanal.AlAsync().ConfigureAwait(false);
                    if (gelen == null || gelen.Tur == MesajTuru.Ayril)
                        break;

                    await GelenMesajiIsleAsync(istemci, gelen).ConfigureAwait(false);
                }
            }
            catch (GecersizMesajException)
            {
                Gunluk(GunlukTuru.Hata, adres + " geçersiz veri gönderdi; bağlantısı kapatıldı.");
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException || ex is InvalidOperationException)
            {
                // Bağlantı koptu; istemci aşağıda listeden çıkarılır.
            }
            finally
            {
                kanal.Kapat();
                if (istemci != null)
                    await ListedenCikarAsync(istemci).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// İlk mesajın geçerli bir katılma isteği olmasını bekler. Kabul edilirse istemciyi döndürür,
        /// reddedilirse nedenini istemciye bildirip null döner.
        /// </summary>
        private async Task<BagliIstemci?> KatilimiIsleAsync(MesajKanali kanal, string adres)
        {
            Task<Mesaj?> ilkMesaj = kanal.AlAsync();
            if (await Task.WhenAny(ilkMesaj, Task.Delay(ProtokolSabitleri.ZamanAsimi)).ConfigureAwait(false) != ilkMesaj)
            {
                Gunluk(GunlukTuru.Hata, adres + " katılma isteği göndermedi; bağlantı kapatıldı.");
                return null;
            }

            Mesaj? istek = await ilkMesaj.ConfigureAwait(false);
            if (istek == null || istek.Tur != MesajTuru.Katil)
            {
                Gunluk(GunlukTuru.Hata, adres + " geçersiz bir ilk mesaj gönderdi; bağlantı kapatıldı.");
                return null;
            }

            string ad = istek.Gonderen.Trim();
            string? hata = KullaniciAdiKurali.Denetle(ad);
            BagliIstemci? yeni = null;

            lock (kilit)
            {
                if (hata == null && istemciler.Any(i => string.Equals(i.KullaniciAdi, ad, StringComparison.CurrentCultureIgnoreCase)))
                    hata = "\"" + ad + "\" adı şu anda kullanılıyor. Başka bir ad seçin.";

                if (hata == null)
                {
                    yeni = new BagliIstemci(++sonId, ad, adres, kanal);
                    istemciler.Add(yeni);
                }
            }

            if (yeni == null)
            {
                await kanal.GonderAsync(new Mesaj
                {
                    Tur = MesajTuru.KatilimRed,
                    Gonderen = ProtokolSabitleri.SunucuAdi,
                    Metin = hata ?? "Katılım reddedildi.",
                    Zaman = DateTime.Now
                }).ConfigureAwait(false);
                Gunluk(GunlukTuru.Hata, adres + " reddedildi: " + hata);
                return null;
            }

            try
            {
                await kanal.GonderAsync(new Mesaj
                {
                    Tur = MesajTuru.KatilimOnay,
                    Gonderen = ProtokolSabitleri.SunucuAdi,
                    Alici = ad,
                    Metin = "Sohbete hoş geldin, " + ad + "!",
                    Zaman = DateTime.Now
                }).ConfigureAwait(false);
            }
            catch
            {
                // Onay gönderilemediyse istemci listede kalmasın.
                lock (kilit)
                    istemciler.Remove(yeni);
                throw;
            }

            Gunluk(GunlukTuru.Katilim, ad + " katıldı (" + adres + ").");
            IstemciKatildi?.Invoke(this, yeni);

            await HerkeseGonderAsync(Mesaj.BilgiMesaji(ad + " sohbete katıldı.")).ConfigureAwait(false);
            await KullaniciListesiniGonderAsync().ConfigureAwait(false);
            return yeni;
        }

        private async Task GelenMesajiIsleAsync(BagliIstemci gonderen, Mesaj gelen)
        {
            string metin = gelen.Metin.Trim();
            if (metin.Length == 0)
                return;
            if (metin.Length > ProtokolSabitleri.AzamiMesajUzunlugu)
                metin = metin.Substring(0, ProtokolSabitleri.AzamiMesajUzunlugu);

            if (gelen.Tur == MesajTuru.Genel)
            {
                // Gönderen adı istemcinin yazdığından değil, sunucunun bildiği kimlikten alınır.
                Mesaj yayin = Mesaj.GenelMesaj(gonderen.KullaniciAdi, metin);
                MesajSay(gonderen);
                await HerkeseGonderAsync(yayin).ConfigureAwait(false);
                Gunluk(GunlukTuru.Mesaj, gonderen.KullaniciAdi + ": " + metin);
                MesajIletildi?.Invoke(this, yayin);
            }
            else if (gelen.Tur == MesajTuru.Ozel)
            {
                BagliIstemci? alici = Istemciler().FirstOrDefault(i =>
                    string.Equals(i.KullaniciAdi, gelen.Alici.Trim(), StringComparison.CurrentCultureIgnoreCase));

                if (alici == null)
                {
                    await GuvenliGonderAsync(gonderen, Mesaj.BilgiMesaji(
                        "\"" + gelen.Alici + "\" çevrimiçi değil; özel mesaj iletilemedi.")).ConfigureAwait(false);
                    return;
                }

                Mesaj ozel = Mesaj.OzelMesaj(gonderen.KullaniciAdi, alici.KullaniciAdi, metin);
                MesajSay(gonderen);
                await GuvenliGonderAsync(alici, ozel).ConfigureAwait(false);
                if (alici != gonderen)
                    await GuvenliGonderAsync(gonderen, ozel).ConfigureAwait(false);

                // Özel mesajın içeriği sunucu günlüğüne yazılmaz.
                Gunluk(GunlukTuru.Mesaj, gonderen.KullaniciAdi + " → " + alici.KullaniciAdi + " (özel mesaj)");
                MesajIletildi?.Invoke(this, ozel);
            }
        }

        private void MesajSay(BagliIstemci gonderen)
        {
            gonderen.MesajSayisiniArtir();
            Interlocked.Increment(ref toplamMesaj);
        }

        private async Task ListedenCikarAsync(BagliIstemci istemci)
        {
            bool cikarildi;
            lock (kilit)
                cikarildi = istemciler.Remove(istemci);

            if (!cikarildi)
                return;

            string neden = istemci.CikarilmaNedeni ?? "ayrıldı";
            Gunluk(GunlukTuru.Ayrilma, istemci.KullaniciAdi + " " + neden + ".");
            IstemciAyrildi?.Invoke(this, istemci);

            if (Calisiyor)
            {
                await HerkeseGonderAsync(Mesaj.BilgiMesaji(istemci.KullaniciAdi + " " + neden + ".")).ConfigureAwait(false);
                await KullaniciListesiniGonderAsync().ConfigureAwait(false);
            }
        }

        private Task KullaniciListesiniGonderAsync()
        {
            List<string> adlar = Istemciler()
                .Select(i => i.KullaniciAdi)
                .OrderBy(a => a, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            return HerkeseGonderAsync(new Mesaj
            {
                Tur = MesajTuru.KullaniciListesi,
                Gonderen = ProtokolSabitleri.SunucuAdi,
                Kullanicilar = adlar,
                Zaman = DateTime.Now
            });
        }

        private async Task HerkeseGonderAsync(Mesaj mesaj)
        {
            foreach (BagliIstemci istemci in Istemciler())
                await GuvenliGonderAsync(istemci, mesaj).ConfigureAwait(false);
        }

        /// <summary>Gönderim başarısız olursa o istemcinin bağlantısı kapatılır; diğerleri etkilenmez.</summary>
        private static async Task GuvenliGonderAsync(BagliIstemci hedef, Mesaj mesaj)
        {
            try
            {
                await hedef.Kanal.GonderAsync(mesaj).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is SocketException || ex is InvalidOperationException)
            {
                hedef.Kanal.Kapat();
            }
        }

        private void Gunluk(GunlukTuru tur, string metin)
        {
            GunlugeYazildi?.Invoke(this, new GunlukKaydi(tur, metin));
        }
    }
}
