using System;
using System.Linq;

namespace YMH219_ChatApp.Ortak
{
    /// <summary>
    /// Kullanıcı adının geçerli olup olmadığını denetler: 3-20 karakter; harf, rakam, nokta, alt çizgi
    /// veya tire içerebilir; "Sunucu" gibi ayrılmış adlar kullanılamaz.
    /// </summary>
    public static class KullaniciAdiKurali
    {
        public const int EnAzUzunluk = 3;
        public const int EnCokUzunluk = 20;

        /// <summary>Ad geçerliyse null, değilse kullanıcıya gösterilecek açıklamayı döndürür.</summary>
        public static string? Denetle(string? ad)
        {
            string temiz = (ad ?? "").Trim();

            if (temiz.Length < EnAzUzunluk || temiz.Length > EnCokUzunluk)
                return "Kullanıcı adı " + EnAzUzunluk + "-" + EnCokUzunluk + " karakter olmalıdır.";

            if (!temiz.All(c => char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-'))
                return "Kullanıcı adında yalnızca harf, rakam, nokta, alt çizgi ve tire kullanılabilir.";

            if (string.Equals(temiz, ProtokolSabitleri.SunucuAdi, StringComparison.OrdinalIgnoreCase))
                return "\"" + ProtokolSabitleri.SunucuAdi + "\" adı kullanılamaz.";

            return null;
        }
    }
}
