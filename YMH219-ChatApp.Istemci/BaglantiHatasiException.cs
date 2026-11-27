using System;

namespace YMH219_ChatApp.Istemci
{
    /// <summary>Bağlanma sırasında oluşan, kullanıcıya olduğu gibi gösterilebilecek hata.</summary>
    public class BaglantiHatasiException : Exception
    {
        public BaglantiHatasiException(string mesaj)
            : base(mesaj)
        {
        }

        public BaglantiHatasiException(string mesaj, Exception icHata)
            : base(mesaj, icHata)
        {
        }
    }

    /// <summary>Bağlantının neden ve nasıl kesildiği.</summary>
    public class BaglantiKesildiEventArgs : EventArgs
    {
        public BaglantiKesildiEventArgs(bool kullaniciIstedi, string neden)
        {
            KullaniciIstedi = kullaniciIstedi;
            Neden = neden;
        }

        /// <summary>Bağlantıyı kullanıcı mı kesti (true), yoksa koptu mu (false)?</summary>
        public bool KullaniciIstedi { get; }

        public string Neden { get; }
    }
}
