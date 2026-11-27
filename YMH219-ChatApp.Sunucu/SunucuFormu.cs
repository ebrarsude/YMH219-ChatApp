using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using YMH219_ChatApp.Ortak;

namespace YMH219_ChatApp.Sunucu
{
    /// <summary>
    /// Sunucu penceresi: sunucuyu başlatıp durdurur, bağlı istemcileri ve sunucu günlüğünü gösterir,
    /// duyuru gönderir ve istenen istemciyi sohbetten çıkarır.
    /// </summary>
    public partial class SunucuFormu : Form
    {
        private readonly SohbetSunucusu sunucu = new SohbetSunucusu();
        private bool kapanisOnaylandi;
        private List<IPAddress> yerelAdresler = new List<IPAddress>();

        public SunucuFormu()
        {
            InitializeComponent();

            sunucu.IstemciKatildi += Sunucu_IstemciKatildi;
            sunucu.IstemciAyrildi += Sunucu_IstemciAyrildi;
            sunucu.MesajIletildi += Sunucu_MesajIletildi;
            sunucu.GunlugeYazildi += Sunucu_GunlugeYazildi;
        }

        private void SunucuFormu_Load(object sender, EventArgs e)
        {
            yerelAdresler = AdresSecenegi.YerelIPv4Adresleri();
            foreach (AdresSecenegi secenek in AdresSecenegi.Secenekler())
                cmbAdres.Items.Add(secenek);
            cmbAdres.SelectedIndex = 0;
            nudPort.Value = ProtokolSabitleri.VarsayilanPort;

            ArayuzuGuncelle();
        }

        private void cmbAdres_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Bilgi çubuğu, seçilen dinleme adresine göre istemcilerin nasıl bağlanacağını gösterir.
            if (cmbAdres.SelectedItem is AdresSecenegi secenek)
                lblIpAdresleri.Text = AdresSecenegi.ErisimBilgisi(secenek.Adres, yerelAdresler);
        }

        private async void SunucuFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (kapanisOnaylandi || !sunucu.Calisiyor)
                return;

            e.Cancel = true;
            int bagli = sunucu.Istemciler().Count;
            DialogResult cevap = MessageBox.Show(this,
                "Sunucu çalışıyor" + (bagli > 0 ? " ve " + bagli + " istemci bağlı" : "") + ".\nKapatılırsa bütün bağlantılar kesilecek. Kapatılsın mı?",
                "Sunucuyu kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            await sunucu.DurdurAsync();
            kapanisOnaylandi = true;
            Close();
        }

        // ------------------------------------------------------------------
        //  Başlat / durdur
        // ------------------------------------------------------------------

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            AdresSecenegi secenek = cmbAdres.SelectedItem as AdresSecenegi ?? new AdresSecenegi("", IPAddress.Any);
            int port = (int)nudPort.Value;

            try
            {
                sunucu.Baslat(secenek.Adres, port);
            }
            catch (SocketException ex)
            {
                string aciklama = ex.SocketErrorCode == SocketError.AddressAlreadyInUse
                    ? port + " numaralı port başka bir uygulama tarafından kullanılıyor. Farklı bir port seçin."
                    : "Sunucu başlatılamadı: " + ex.Message;
                MessageBox.Show(this, aciklama, "Sunucu başlatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ArayuzuGuncelle();
        }

        private async void btnDurdur_Click(object sender, EventArgs e)
        {
            btnDurdur.Enabled = false;
            await sunucu.DurdurAsync();
            lvIstemciler.Items.Clear();
            ArayuzuGuncelle();
        }

        // ------------------------------------------------------------------
        //  İstemci çıkarma ve duyuru
        // ------------------------------------------------------------------

        private void lvIstemciler_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnCikar.Enabled = sunucu.Calisiyor && lvIstemciler.SelectedItems.Count == 1;
        }

        private async void btnCikar_Click(object sender, EventArgs e)
        {
            if (lvIstemciler.SelectedItems.Count != 1 || !(lvIstemciler.SelectedItems[0].Tag is BagliIstemci istemci))
                return;

            DialogResult cevap = MessageBox.Show(this, istemci.KullaniciAdi + " sohbetten çıkarılsın mı?",
                "İstemciyi çıkar", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap == DialogResult.Yes)
                await sunucu.IstemciyiCikarAsync(istemci.Id);
        }

        private async void btnDuyuru_Click(object sender, EventArgs e)
        {
            string metin = txtDuyuru.Text.Trim();
            if (metin.Length == 0)
                return;

            if (!sunucu.Calisiyor)
            {
                MessageBox.Show(this, "Duyuru göndermek için önce sunucuyu başlatın.", "Sunucu çalışmıyor",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await sunucu.DuyuruGonderAsync(metin);
            txtDuyuru.Clear();
        }

        private void txtDuyuru_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnDuyuru.PerformClick();
            }
        }

        // ------------------------------------------------------------------
        //  Sunucu olayları (arka plan iş parçacığından gelir)
        // ------------------------------------------------------------------

        private void Sunucu_IstemciKatildi(object? sender, BagliIstemci istemci)
        {
            ArayuzdeCalistir(() =>
            {
                ListViewItem satir = new ListViewItem(istemci.KullaniciAdi) { Tag = istemci, Name = istemci.Id.ToString() };
                satir.SubItems.Add(istemci.UzakAdres);
                satir.SubItems.Add(istemci.BaglanmaZamani.ToString("HH:mm:ss"));
                satir.SubItems.Add("0");
                lvIstemciler.Items.Add(satir);
                IstatistigiGoster();
            });
        }

        private void Sunucu_IstemciAyrildi(object? sender, BagliIstemci istemci)
        {
            ArayuzdeCalistir(() =>
            {
                lvIstemciler.Items.RemoveByKey(istemci.Id.ToString());
                btnCikar.Enabled = sunucu.Calisiyor && lvIstemciler.SelectedItems.Count == 1;
                IstatistigiGoster();
            });
        }

        private void Sunucu_MesajIletildi(object? sender, Mesaj mesaj)
        {
            ArayuzdeCalistir(() =>
            {
                foreach (ListViewItem satir in lvIstemciler.Items)
                {
                    if (satir.Tag is BagliIstemci istemci && istemci.KullaniciAdi == mesaj.Gonderen)
                        satir.SubItems[3].Text = istemci.MesajSayisi.ToString();
                }
                IstatistigiGoster();
            });
        }

        private void Sunucu_GunlugeYazildi(object? sender, GunlukKaydi kayit)
        {
            ArayuzdeCalistir(() => GunlugeEkle(kayit));
        }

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
        //  Görünüm
        // ------------------------------------------------------------------

        private void GunlugeEkle(GunlukKaydi kayit)
        {
            Color renk;
            switch (kayit.Tur)
            {
                case GunlukTuru.Katilim:
                    renk = Color.FromArgb(46, 125, 50);
                    break;
                case GunlukTuru.Ayrilma:
                    renk = Color.FromArgb(230, 81, 0);
                    break;
                case GunlukTuru.Hata:
                    renk = Color.FromArgb(198, 40, 40);
                    break;
                case GunlukTuru.Mesaj:
                    renk = Color.FromArgb(33, 33, 33);
                    break;
                default:
                    renk = Color.FromArgb(21, 101, 192);
                    break;
            }

            rtbGunluk.SelectionStart = rtbGunluk.TextLength;
            rtbGunluk.SelectionColor = Color.FromArgb(128, 134, 139);
            rtbGunluk.SelectedText = kayit.Zaman.ToString("HH:mm:ss") + "  ";
            rtbGunluk.SelectionColor = renk;
            rtbGunluk.SelectedText = kayit.Metin + Environment.NewLine;
            rtbGunluk.ScrollToCaret();
        }

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            IstatistigiGoster();
        }

        private void IstatistigiGoster()
        {
            string sure = "--:--:--";
            if (sunucu.BaslamaZamani.HasValue)
            {
                TimeSpan gecen = DateTime.Now - sunucu.BaslamaZamani.Value;
                sure = ((int)gecen.TotalHours).ToString("00") + ":" + gecen.Minutes.ToString("00") + ":" + gecen.Seconds.ToString("00");
            }

            lblIstatistik.Text = "Bağlı: " + lvIstemciler.Items.Count + "     Mesaj: " + sunucu.ToplamMesajSayisi + "     Süre: " + sure;
        }

        private void ArayuzuGuncelle()
        {
            bool calisiyor = sunucu.Calisiyor;

            cmbAdres.Enabled = !calisiyor;
            nudPort.Enabled = !calisiyor;
            btnBaslat.Enabled = !calisiyor;
            btnDurdur.Enabled = calisiyor;
            btnDuyuru.Enabled = calisiyor;
            btnCikar.Enabled = calisiyor && lvIstemciler.SelectedItems.Count == 1;
            zamanlayici.Enabled = calisiyor;

            if (calisiyor)
            {
                lblDurum.Text = "ÇALIŞIYOR  :" + sunucu.Port;
                lblDurum.BackColor = Color.FromArgb(67, 160, 71);
                Text = "Sohbet Sunucusu (port " + sunucu.Port + ") - YMH219";
            }
            else
            {
                lblDurum.Text = "DURDU";
                lblDurum.BackColor = Color.FromArgb(120, 144, 156);
                Text = "Sohbet Sunucusu - YMH219";
            }

            IstatistigiGoster();
        }
    }
}
