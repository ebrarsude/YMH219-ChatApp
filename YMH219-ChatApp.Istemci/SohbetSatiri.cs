using System;
using YMH219_ChatApp.Ortak;

namespace YMH219_ChatApp.Istemci
{
    /// <summary>Sohbet ekranındaki bir satırın türü.</summary>
    public enum SatirTuru
    {
        /// <summary>Bu kullanıcının gönderdiği genel mesaj.</summary>
        Benim,

        /// <summary>Başka birinin gönderdiği genel mesaj.</summary>
        Baskasi,

        /// <summary>Gönderilen ya da alınan özel mesaj.</summary>
        Ozel,

        /// <summary>Sunucu bildirimi veya istemcinin kendi uyarısı.</summary>
        Bilgi
    }

    /// <summary>Sohbet ekranında gösterilen ve geçmiş dosyasına yazılan bir satır.</summary>
    public sealed class SohbetSatiri
    {
        public SohbetSatiri(DateTime zaman, SatirTuru tur, string gonderen, string alici, string metin, bool benGonderdim)
        {
            Zaman = zaman;
            Tur = tur;
            Gonderen = gonderen;
            Alici = alici;
            Metin = metin;
            BenGonderdim = benGonderdim;
        }

        public DateTime Zaman { get; }

        public SatirTuru Tur { get; }

        public string Gonderen { get; }

        public string Alici { get; }

        public string Metin { get; }

        /// <summary>Satırdaki mesajı bu kullanıcı mı gönderdi? (Balonun sağda mı solda mı çizileceği)</summary>
        public bool BenGonderdim { get; }

        /// <summary>Sunucudan gelen mesajı, kimin gönderdiğine göre ekran satırına çevirir.</summary>
        public static SohbetSatiri MesajdanOlustur(Mesaj mesaj, string benimAdim)
        {
            bool ben = string.Equals(mesaj.Gonderen, benimAdim, StringComparison.CurrentCultureIgnoreCase);
            switch (mesaj.Tur)
            {
                case MesajTuru.Genel:
                    return new SohbetSatiri(mesaj.Zaman, ben ? SatirTuru.Benim : SatirTuru.Baskasi, mesaj.Gonderen, "", mesaj.Metin, ben);
                case MesajTuru.Ozel:
                    return new SohbetSatiri(mesaj.Zaman, SatirTuru.Ozel, mesaj.Gonderen, mesaj.Alici, mesaj.Metin, ben);
                default:
                    return Bilgi(mesaj.Zaman, mesaj.Metin);
            }
        }

        public static SohbetSatiri Bilgi(DateTime zaman, string metin)
        {
            return new SohbetSatiri(zaman, SatirTuru.Bilgi, "", "", metin, false);
        }

        /// <summary>Balonun üstünde gösterilen başlık (gönderen ya da özel mesaj yönü).</summary>
        public string BaslikMetni()
        {
            switch (Tur)
            {
                case SatirTuru.Baskasi:
                    return Gonderen;
                case SatirTuru.Ozel:
                    return BenGonderdim ? "Özel → " + Alici : "Özel ← " + Gonderen;
                default:
                    return "";
            }
        }

        /// <summary>Geçmiş dosyasındaki satır biçimi.</summary>
        public string DosyaSatiri()
        {
            string zaman = "[" + Zaman.ToString("dd.MM.yyyy HH:mm:ss") + "] ";
            switch (Tur)
            {
                case SatirTuru.Ozel:
                    return zaman + "(özel) " + Gonderen + " → " + Alici + ": " + Metin;
                case SatirTuru.Bilgi:
                    return zaman + "* " + Metin;
                default:
                    return zaman + Gonderen + ": " + Metin;
            }
        }
    }
}
