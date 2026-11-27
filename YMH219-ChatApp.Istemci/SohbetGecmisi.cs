using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YMH219_ChatApp.Istemci
{
    /// <summary>Sohbet ekranındaki satırları zaman bilgisiyle bir metin dosyasına yazar.</summary>
    public static class SohbetGecmisi
    {
        public static void Kaydet(string dosyaYolu, string kullaniciAdi, IEnumerable<SohbetSatiri> satirlar)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
            {
                yazici.WriteLine("YMH219 ChatApp - Sohbet Geçmişi");
                yazici.WriteLine("Kullanıcı : " + kullaniciAdi);
                yazici.WriteLine("Kayıt     : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                yazici.WriteLine(new string('-', 50));

                foreach (SohbetSatiri satir in satirlar)
                    yazici.WriteLine(satir.DosyaSatiri());
            }
        }

        public static string DosyaAdiOner(string kullaniciAdi)
        {
            return "sohbet_" + (kullaniciAdi.Length > 0 ? kullaniciAdi + "_" : "") + DateTime.Now.ToString("yyyy-MM-dd_HHmm") + ".txt";
        }
    }
}
