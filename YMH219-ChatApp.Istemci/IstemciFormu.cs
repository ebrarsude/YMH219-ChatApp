using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using YMH219_ChatApp.Ortak;

namespace YMH219_ChatApp.Istemci
{
    /// <summary>
    /// Sohbet istemcisinin penceresi: sunucuya bağlanma, mesaj gönderme, çevrimiçi kişiler,
    /// özel mesaj ve sohbet geçmişini kaydetme.
    /// </summary>
    public partial class IstemciFormu : Form
    {
        private enum BaglantiDurumu
        {
            Kopuk,
            Baglaniyor,
            Bagli
        }

        private readonly SohbetIstemcisi istemci = new SohbetIstemcisi();

        /// <summary>Özel mesaj alıcısı; null ise mesajlar herkese gider.</summary>
        private string? ozelAlici;

        public IstemciFormu()
        {
            InitializeComponent();

            istemci.MesajAlindi += Istemci_MesajAlindi;
            istemci.KullanicilarDegisti += Istemci_KullanicilarDegisti;
            istemci.BaglantiKesildi += Istemci_BaglantiKesildi;
        }

        private void IstemciFormu_Load(object sender, EventArgs e)
        {
            nudPort.Value = ProtokolSabitleri.VarsayilanPort;
            ArayuzuAyarla(BaglantiDurumu.Kopuk);
            mesajAkisi.SatirEkle(SohbetSatiri.Bilgi(DateTime.Now, "Sunucu adresini ve kullanıcı adını yazıp \"Bağlan\"a basın."));
            txtKullaniciAdi.Focus();
        }

        private void IstemciFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (istemci.Bagli)
            {
                // Sunucuya ayrıldığımız bildirilir; en fazla bir saniye beklenir.
                istemci.BaglantiyiKesAsync().Wait(1000);
            }
        }

        // ------------------------------------------------------------------
        //  Bağlanma ve bağlantıyı kesme
        // ------------------------------------------------------------------

        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            ArayuzuAyarla(BaglantiDurumu.Baglaniyor);

            try
            {
                await istemci.BaglanAsync(txtSunucu.Text, (int)nudPort.Value, txtKullaniciAdi.Text);
            }
            catch (BaglantiHatasiException ex)
            {
                ArayuzuAyarla(BaglantiDurumu.Kopuk);
                mesajAkisi.SatirEkle(SohbetSatiri.Bilgi(DateTime.Now, "Bağlanılamadı: " + ex.Message));
                MessageBox.Show(this, ex.Message, "Bağlanılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return;
            }

            ArayuzuAyarla(BaglantiDurumu.Bagli);
            txtMesaj.Focus();
        }

        private async void btnKes_Click(object sender, EventArgs e)
        {
            btnKes.Enabled = false;
            await istemci.BaglantiyiKesAsync();
        }

        private void txtKullaniciAdi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnBaglan.Enabled)
            {
                e.SuppressKeyPress = true;
                btnBaglan.PerformClick();
            }
        }

        // ------------------------------------------------------------------
        //  Mesaj gönderme
        // ------------------------------------------------------------------

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0 || !istemci.Bagli)
                return;

            try
            {
                if (ozelAlici == null)
                    await istemci.GenelMesajGonderAsync(metin);
                else
                    await istemci.OzelMesajGonderAsync(ozelAlici, metin);

                txtMesaj.Clear();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Mesaj çok uzun", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidOperationException)
            {
                // Bağlantı koptuysa BaglantiKesildi olayı arayüzü ayrıca günceller.
                mesajAkisi.SatirEkle(SohbetSatiri.Bilgi(DateTime.Now, "Mesaj gönderilemedi: " + ex.Message));
            }

            txtMesaj.Focus();
        }

        private void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnGonder.PerformClick();
            }
        }

        private void lstKullanicilar_SelectedIndexChanged(object sender, EventArgs e)
        {
            ozelAlici = lstKullanicilar.SeciliAlici();
            AliciyiGoster();
            if (istemci.Bagli)
                txtMesaj.Focus();
        }

        private void AliciyiGoster()
        {
            if (ozelAlici == null)
            {
                lblAlici.Text = "Alıcı: Herkes";
                lblAlici.ForeColor = Color.FromArgb(57, 73, 171);
            }
            else
            {
                lblAlici.Text = "Alıcı: " + ozelAlici + " (özel mesaj)";
                lblAlici.ForeColor = Color.FromArgb(123, 31, 162);
            }
        }

        // ------------------------------------------------------------------
        //  Sohbet geçmişi
        // ------------------------------------------------------------------

        private void btnGecmisiKaydet_Click(object sender, EventArgs e)
        {
            List<SohbetSatiri> satirlar = mesajAkisi.Satirlar.ToList();
            if (!satirlar.Any(s => s.Tur != SatirTuru.Bilgi))
            {
                MessageBox.Show(this, "Kaydedilecek mesaj yok.", "Geçmişi kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Title = "Sohbet geçmişini kaydet";
                pencere.Filter = "Metin dosyası (*.txt)|*.txt";
                pencere.DefaultExt = "txt";
                pencere.FileName = SohbetGecmisi.DosyaAdiOner(istemci.KullaniciAdi);

                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    SohbetGecmisi.Kaydet(pencere.FileName, istemci.KullaniciAdi, satirlar);
                    mesajAkisi.SatirEkle(SohbetSatiri.Bilgi(DateTime.Now, "Sohbet geçmişi kaydedildi: " + pencere.FileName));
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Geçmiş kaydedilemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ------------------------------------------------------------------
        //  İstemci olayları (arka plan iş parçacığından gelir)
        // ------------------------------------------------------------------

        private void Istemci_MesajAlindi(object? sender, Mesaj mesaj)
        {
            ArayuzdeCalistir(() => mesajAkisi.SatirEkle(SohbetSatiri.MesajdanOlustur(mesaj, istemci.KullaniciAdi)));
        }

        private void Istemci_KullanicilarDegisti(object? sender, IReadOnlyList<string> adlar)
        {
            ArayuzdeCalistir(() =>
            {
                string? onceki = ozelAlici;
                lstKullanicilar.Guncelle(adlar, istemci.KullaniciAdi);
                lblCevrimici.Text = "Çevrimiçi (" + adlar.Count + ")";

                ozelAlici = lstKullanicilar.SeciliAlici();
                AliciyiGoster();

                if (onceki != null && ozelAlici == null)
                    mesajAkisi.SatirEkle(SohbetSatiri.Bilgi(DateTime.Now, onceki + " çevrimdışı; alıcı \"Herkes\" olarak değiştirildi."));
            });
        }

        private void Istemci_BaglantiKesildi(object? sender, BaglantiKesildiEventArgs e)
        {
            ArayuzdeCalistir(() =>
            {
                mesajAkisi.SatirEkle(SohbetSatiri.Bilgi(DateTime.Now, e.Neden));
                ArayuzuAyarla(BaglantiDurumu.Kopuk);

                if (!e.KullaniciIstedi)
                    MessageBox.Show(this, e.Neden, "Bağlantı kesildi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }

        /// <summary>Arka plandan gelen işi arayüz iş parçacığında çalıştırır; pencere kapanıyorsa yok sayar.</summary>
        private void ArayuzdeCalistir(Action islem)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(islem);
            }
            catch (InvalidOperationException)
            {
                // Pencere kapanırken gelen olaylar yok sayılır.
            }
        }

        // ------------------------------------------------------------------
        //  Arayüz durumu
        // ------------------------------------------------------------------

        private void ArayuzuAyarla(BaglantiDurumu durum)
        {
            bool kopuk = durum == BaglantiDurumu.Kopuk;
            bool bagli = durum == BaglantiDurumu.Bagli;

            txtSunucu.Enabled = kopuk;
            nudPort.Enabled = kopuk;
            txtKullaniciAdi.Enabled = kopuk;
            btnBaglan.Enabled = kopuk;
            btnKes.Enabled = bagli;
            txtMesaj.Enabled = bagli;
            btnGonder.Enabled = bagli;

            switch (durum)
            {
                case BaglantiDurumu.Baglaniyor:
                    DurumGoster("BAĞLANIYOR…", Color.FromArgb(251, 140, 0));
                    break;
                case BaglantiDurumu.Bagli:
                    DurumGoster("BAĞLI: " + istemci.KullaniciAdi, Color.FromArgb(67, 160, 71));
                    Text = istemci.KullaniciAdi + " - Sohbet İstemcisi - YMH219";
                    break;
                default:
                    DurumGoster("BAĞLI DEĞİL", Color.FromArgb(120, 144, 156));
                    Text = "Sohbet İstemcisi - YMH219";
                    lstKullanicilar.Temizle();
                    lblCevrimici.Text = "Çevrimiçi";
                    ozelAlici = null;
                    AliciyiGoster();
                    break;
            }
        }

        private void DurumGoster(string metin, Color renk)
        {
            lblDurum.Text = metin;
            lblDurum.BackColor = renk;
        }
    }
}
