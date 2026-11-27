using System;

namespace YMH219_ChatApp.Sunucu
{
    /// <summary>Sunucu günlüğündeki bir satırın türü; arayüz satırları türe göre renklendirir.</summary>
    public enum GunlukTuru
    {
        Bilgi,
        Katilim,
        Ayrilma,
        Mesaj,
        Hata
    }

    /// <summary>Sunucu günlüğüne yazılan bir satır.</summary>
    public sealed class GunlukKaydi
    {
        public GunlukKaydi(GunlukTuru tur, string metin)
        {
            Zaman = DateTime.Now;
            Tur = tur;
            Metin = metin;
        }

        public DateTime Zaman { get; }

        public GunlukTuru Tur { get; }

        public string Metin { get; }
    }
}
