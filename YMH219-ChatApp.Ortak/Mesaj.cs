using System;
using System.Collections.Generic;

namespace YMH219_ChatApp.Ortak
{
    /// <summary>
    /// Ağ üzerinden gönderilen tek bir mesaj. Her mesaj JSON'a çevrilip tek satır olarak gönderilir.
    /// </summary>
    public class Mesaj
    {
        public MesajTuru Tur { get; set; }

        /// <summary>Mesajı gönderen kullanıcı; sunucunun kendi mesajlarında "Sunucu".</summary>
        public string Gonderen { get; set; } = "";

        /// <summary>Özel mesajın alıcısı; diğer mesajlarda boştur.</summary>
        public string Alici { get; set; } = "";

        public string Metin { get; set; } = "";

        /// <summary>Mesajın sunucudan geçtiği zaman.</summary>
        public DateTime Zaman { get; set; }

        /// <summary>Yalnızca KullaniciListesi mesajında dolu: çevrimiçi kullanıcı adları.</summary>
        public List<string> Kullanicilar { get; set; } = new List<string>();

        public static Mesaj KatilmaIstegi(string kullaniciAdi)
        {
            return new Mesaj { Tur = MesajTuru.Katil, Gonderen = kullaniciAdi, Zaman = DateTime.Now };
        }

        public static Mesaj GenelMesaj(string gonderen, string metin)
        {
            return new Mesaj { Tur = MesajTuru.Genel, Gonderen = gonderen, Metin = metin, Zaman = DateTime.Now };
        }

        public static Mesaj OzelMesaj(string gonderen, string alici, string metin)
        {
            return new Mesaj { Tur = MesajTuru.Ozel, Gonderen = gonderen, Alici = alici, Metin = metin, Zaman = DateTime.Now };
        }

        public static Mesaj BilgiMesaji(string metin)
        {
            return new Mesaj { Tur = MesajTuru.Bilgi, Gonderen = ProtokolSabitleri.SunucuAdi, Metin = metin, Zaman = DateTime.Now };
        }

        public override string ToString()
        {
            return Tur + " " + Gonderen + (Alici.Length > 0 ? " -> " + Alici : "") + ": " + Metin;
        }
    }
}
