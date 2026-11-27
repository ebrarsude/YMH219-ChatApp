using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_ChatApp.Istemci
{
    /// <summary>
    /// Çevrimiçi kullanıcıları baş harfli renkli yuvarlaklarla gösteren liste. İlk satır "Herkes"tir;
    /// başka bir kullanıcı seçilirse mesajlar ona özel gönderilir.
    /// </summary>
    public class KullaniciListesiKutusu : ListBox
    {
        public const string HerkesSatiri = "Herkes";

        private static readonly Color[] AvatarRenkleri =
        {
            Color.FromArgb(229, 57, 53), Color.FromArgb(216, 27, 96), Color.FromArgb(142, 36, 170),
            Color.FromArgb(57, 73, 171), Color.FromArgb(3, 155, 229), Color.FromArgb(0, 137, 123),
            Color.FromArgb(67, 160, 71), Color.FromArgb(244, 81, 30), Color.FromArgb(109, 76, 65)
        };

        private readonly Font adFontu = new Font("Segoe UI", 9.5f);
        private readonly Font harfFontu = new Font("Segoe UI", 9f, FontStyle.Bold);
        private string benimAdim = "";

        public KullaniciListesiKutusu()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            IntegralHeight = false;
            ItemHeight = Math.Min(255, adFontu.Height + 18);
        }

        /// <summary>Listeyi sunucudan gelen adlarla yeniler; seçili kişi hâlâ çevrimiçiyse seçili kalır.</summary>
        public void Guncelle(IEnumerable<string> adlar, string kendiAdim)
        {
            string? onceki = SelectedItem as string;
            benimAdim = kendiAdim;

            BeginUpdate();
            Items.Clear();
            Items.Add(HerkesSatiri);
            foreach (string ad in adlar)
                Items.Add(ad);
            EndUpdate();

            int sira = onceki == null ? 0 : Items.IndexOf(onceki);
            SelectedIndex = sira >= 0 ? sira : 0;
        }

        public void Temizle()
        {
            Items.Clear();
            benimAdim = "";
        }

        /// <summary>Özel mesaj alıcısı: "Herkes" ya da kişinin kendisi seçiliyse null.</summary>
        public string? SeciliAlici()
        {
            string? secili = SelectedItem as string;
            if (secili == null || SelectedIndex == 0 || string.Equals(secili, benimAdim, StringComparison.CurrentCultureIgnoreCase))
                return null;
            return secili;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool secili = (e.State & DrawItemState.Selected) != 0;
            Rectangle satir = e.Bounds;

            using (SolidBrush arkaPlan = new SolidBrush(secili ? Color.FromArgb(219, 228, 255) : BackColor))
                g.FillRectangle(arkaPlan, satir);

            string ad = Items[e.Index] as string ?? "";
            bool herkes = e.Index == 0;
            int cap = satir.Height - 10;
            Rectangle avatar = new Rectangle(satir.X + 8, satir.Y + 5, cap, cap);

            Color renk = herkes ? Color.FromArgb(96, 125, 139) : AvatarRenkleri[(KararliKod(ad) & 0x7fffffff) % AvatarRenkleri.Length];
            using (SolidBrush avatarFircasi = new SolidBrush(renk))
                g.FillEllipse(avatarFircasi, avatar);

            string harf = herkes ? "*" : ad.Substring(0, 1).ToUpper();
            TextRenderer.DrawText(g, harf, harfFontu, avatar, Color.White,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            string gorunen = string.Equals(ad, benimAdim, StringComparison.CurrentCultureIgnoreCase) && !herkes ? ad + " (sen)" : ad;
            Rectangle metin = new Rectangle(avatar.Right + 8, satir.Y, satir.Width - avatar.Right - 12, satir.Height);
            TextRenderer.DrawText(g, gorunen, herkes ? harfFontu : adFontu, metin, ForeColor,
                                  TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        /// <summary>Aynı ad her çalıştırmada aynı rengi alsın diye basit, kararlı bir karma değer.</summary>
        private static int KararliKod(string metin)
        {
            int kod = 17;
            foreach (char c in metin.ToLowerInvariant())
                kod = unchecked(kod * 31 + c);
            return kod;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                adFontu.Dispose();
                harfFontu.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
