using System;
using System.Threading;
using YMH219_ChatApp.Ortak;

namespace YMH219_ChatApp.Sunucu
{
    /// <summary>Sunucuya bağlı ve sohbete katılmış bir istemcinin bilgileri.</summary>
    public sealed class BagliIstemci
    {
        private int mesajSayisi;

        public BagliIstemci(int id, string kullaniciAdi, string uzakAdres, MesajKanali kanal)
        {
            Id = id;
            KullaniciAdi = kullaniciAdi;
            UzakAdres = uzakAdres;
            Kanal = kanal;
            BaglanmaZamani = DateTime.Now;
        }

        public int Id { get; }

        public string KullaniciAdi { get; }

        /// <summary>İstemcinin "IP:port" adresi.</summary>
        public string UzakAdres { get; }

        public DateTime BaglanmaZamani { get; }

        /// <summary>Bu istemcinin gönderdiği sohbet mesajı sayısı.</summary>
        public int MesajSayisi
        {
            get { return Volatile.Read(ref mesajSayisi); }
        }

        /// <summary>İstemci sunucu tarafından çıkarıldıysa günlükte bu neden yazılır.</summary>
        public string? CikarilmaNedeni { get; set; }

        internal MesajKanali Kanal { get; }

        internal void MesajSayisiniArtir()
        {
            Interlocked.Increment(ref mesajSayisi);
        }

        public override string ToString()
        {
            return KullaniciAdi + " (" + UzakAdres + ")";
        }
    }
}
