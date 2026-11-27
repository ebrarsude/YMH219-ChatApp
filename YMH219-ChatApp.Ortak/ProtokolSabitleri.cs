using System;

namespace YMH219_ChatApp.Ortak
{
    /// <summary>Sunucu ve istemcinin ortak kullandığı sabit değerler.</summary>
    public static class ProtokolSabitleri
    {
        public const int VarsayilanPort = 5757;

        /// <summary>Sunucunun kendi mesajlarında gönderen adı.</summary>
        public const string SunucuAdi = "Sunucu";

        /// <summary>Bir sohbet mesajının en fazla karakter sayısı.</summary>
        public const int AzamiMesajUzunlugu = 1000;

        /// <summary>Bağlantı ve katılım yanıtı için beklenecek en uzun süre.</summary>
        public static readonly TimeSpan ZamanAsimi = TimeSpan.FromSeconds(5);
    }
}
