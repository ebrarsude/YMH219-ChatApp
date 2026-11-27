using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YMH219_ChatApp.Istemci
{
    /// <summary>
    /// Sohbet satırlarını konuşma balonları olarak çizen, kaydırılabilir kontrol.
    /// Kendi mesajları sağda, başkalarınınki solda, sunucu bildirimleri ortada gösterilir.
    /// </summary>
    public class MesajAkisi : Panel
    {
        private const int DisBosluk = 12;
        private const int IcBosluk = 10;
        private const int SatirAraligi = 8;
        private const int KoseYaricapi = 12;
        private const float AzamiBalonOrani = 0.72f;

        private static readonly TextFormatFlags MetinBicimi =
            TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;

        private readonly List<SohbetSatiri> satirlar = new List<SohbetSatiri>();
        private readonly List<int> yukseklikler = new List<int>();
        private readonly Font mesajFontu = new Font("Segoe UI", 10f);
        private readonly Font baslikFontu = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private readonly Font zamanFontu = new Font("Segoe UI", 7.5f);
        private readonly Font bilgiFontu = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        private int hesaplananGenislik = -1;
        private int toplamYukseklik;

        public MesajAkisi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoScroll = true;
        }

        public IReadOnlyList<SohbetSatiri> Satirlar
        {
            get { return satirlar; }
        }

        public void SatirEkle(SohbetSatiri satir)
        {
            satirlar.Add(satir);
            int yukseklik = YukseklikHesapla(satir);
            yukseklikler.Add(yukseklik);
            toplamYukseklik += yukseklik;

            AutoScrollMinSize = new Size(0, toplamYukseklik + SatirAraligi);
            AutoScrollPosition = new Point(0, toplamYukseklik);   // en alta kaydır
            Invalidate();
        }

        public void Temizle()
        {
            satirlar.Clear();
            yukseklikler.Clear();
            toplamYukseklik = 0;
            AutoScrollMinSize = Size.Empty;
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Genişlik değişince satırlar yeniden kırılır, yükseklikler yeniden hesaplanır.
            if (ClientSize.Width != hesaplananGenislik)
                TumYukseklikleriHesapla();
        }

        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            // Fare tekerleği çalışsın diye kontrol odak alabilir.
            if (!Focused && CanFocus)
                Focus();
        }

        private void TumYukseklikleriHesapla()
        {
            hesaplananGenislik = ClientSize.Width;
            yukseklikler.Clear();
            toplamYukseklik = 0;
            foreach (SohbetSatiri satir in satirlar)
            {
                int yukseklik = YukseklikHesapla(satir);
                yukseklikler.Add(yukseklik);
                toplamYukseklik += yukseklik;
            }

            AutoScrollMinSize = new Size(0, toplamYukseklik + SatirAraligi);
            Invalidate();
        }

        private int AzamiMetinGenisligi()
        {
            return Math.Max(80, (int)(ClientSize.Width * AzamiBalonOrani) - 2 * IcBosluk);
        }

        private int YukseklikHesapla(SohbetSatiri satir)
        {
            if (satir.Tur == SatirTuru.Bilgi)
            {
                Size bilgi = TextRenderer.MeasureText(satir.Metin, bilgiFontu, new Size(Math.Max(80, ClientSize.Width - 80), int.MaxValue), MetinBicimi);
                return bilgi.Height + 10 + SatirAraligi;
            }

            Size metin = TextRenderer.MeasureText(satir.Metin, mesajFontu, new Size(AzamiMetinGenisligi(), int.MaxValue), MetinBicimi);
            int yukseklik = IcBosluk + metin.Height + 2 + zamanFontu.Height + IcBosluk - 2;
            if (satir.BaslikMetni().Length > 0)
                yukseklik += baslikFontu.Height + 2;
            return yukseklik + SatirAraligi;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int y = SatirAraligi + AutoScrollPosition.Y;
            for (int i = 0; i < satirlar.Count; i++)
            {
                int yukseklik = yukseklikler[i];
                if (y + yukseklik >= e.ClipRectangle.Top && y <= e.ClipRectangle.Bottom)
                {
                    if (satirlar[i].Tur == SatirTuru.Bilgi)
                        BilgiCiz(g, satirlar[i], y);
                    else
                        BalonCiz(g, satirlar[i], y, yukseklik);
                }
                y += yukseklik;
            }
        }

        private void BilgiCiz(Graphics g, SohbetSatiri satir, int y)
        {
            Size boyut = TextRenderer.MeasureText(satir.Metin, bilgiFontu, new Size(Math.Max(80, ClientSize.Width - 80), int.MaxValue), MetinBicimi);
            Rectangle kutu = new Rectangle((ClientSize.Width - boyut.Width) / 2 - 10, y, boyut.Width + 20, boyut.Height + 8);

            using (GraphicsPath yol = YuvarlakDikdortgen(kutu, kutu.Height / 2))
            using (SolidBrush dolgu = new SolidBrush(Color.FromArgb(241, 243, 244)))
                g.FillPath(dolgu, yol);

            TextRenderer.DrawText(g, satir.Metin, bilgiFontu, new Rectangle(kutu.X + 10, kutu.Y + 4, boyut.Width, boyut.Height),
                                  Color.FromArgb(95, 99, 104), MetinBicimi | TextFormatFlags.HorizontalCenter);
        }

        private void BalonCiz(Graphics g, SohbetSatiri satir, int y, int satirYuksekligi)
        {
            string baslik = satir.BaslikMetni();
            string zaman = satir.Zaman.ToString("HH:mm:ss");

            Size metin = TextRenderer.MeasureText(satir.Metin, mesajFontu, new Size(AzamiMetinGenisligi(), int.MaxValue), MetinBicimi);
            Size baslikBoyutu = baslik.Length > 0 ? TextRenderer.MeasureText(baslik, baslikFontu) : Size.Empty;
            Size zamanBoyutu = TextRenderer.MeasureText(zaman, zamanFontu);

            int icGenislik = Math.Max(metin.Width, Math.Max(baslikBoyutu.Width, zamanBoyutu.Width));
            int balonGenisligi = icGenislik + 2 * IcBosluk;
            int balonYuksekligi = satirYuksekligi - SatirAraligi;
            int x = satir.BenGonderdim ? ClientSize.Width - DisBosluk - balonGenisligi : DisBosluk;
            Rectangle balon = new Rectangle(x, y, balonGenisligi, balonYuksekligi);

            Color arkaPlan, yazi, ikincil;
            if (satir.Tur == SatirTuru.Ozel)
            {
                arkaPlan = satir.BenGonderdim ? Color.FromArgb(106, 27, 154) : Color.FromArgb(243, 229, 245);
                yazi = satir.BenGonderdim ? Color.White : Color.FromArgb(33, 33, 33);
                ikincil = satir.BenGonderdim ? Color.FromArgb(225, 190, 231) : Color.FromArgb(123, 31, 162);
            }
            else if (satir.BenGonderdim)
            {
                arkaPlan = Color.FromArgb(57, 73, 171);
                yazi = Color.White;
                ikincil = Color.FromArgb(197, 202, 233);
            }
            else
            {
                arkaPlan = Color.FromArgb(236, 239, 241);
                yazi = Color.FromArgb(33, 33, 33);
                ikincil = Color.FromArgb(57, 73, 171);
            }

            using (GraphicsPath yol = YuvarlakDikdortgen(balon, KoseYaricapi))
            using (SolidBrush dolgu = new SolidBrush(arkaPlan))
                g.FillPath(dolgu, yol);

            int icY = y + IcBosluk - 2;
            if (baslik.Length > 0)
            {
                TextRenderer.DrawText(g, baslik, baslikFontu, new Point(x + IcBosluk, icY), ikincil, TextFormatFlags.NoPrefix);
                icY += baslikFontu.Height + 2;
            }

            TextRenderer.DrawText(g, satir.Metin, mesajFontu, new Rectangle(x + IcBosluk, icY, metin.Width, metin.Height), yazi, MetinBicimi);
            icY += metin.Height + 2;

            Color zamanRengi = satir.BenGonderdim ? ikincil : Color.FromArgb(128, 134, 139);
            TextRenderer.DrawText(g, zaman, zamanFontu, new Point(x + balonGenisligi - IcBosluk - zamanBoyutu.Width, icY), zamanRengi, TextFormatFlags.NoPrefix);
        }

        private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
        {
            int cap = Math.Max(2, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
            yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                mesajFontu.Dispose();
                baslikFontu.Dispose();
                zamanFontu.Dispose();
                bilgiFontu.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
