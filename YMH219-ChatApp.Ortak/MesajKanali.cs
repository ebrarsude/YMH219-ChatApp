using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_ChatApp.Ortak
{
    /// <summary>
    /// Bir TCP bağlantısı üzerinden Mesaj nesneleri gönderip alır. Her mesaj JSON'a çevrilir ve
    /// StreamWriter ile tek satır olarak yazılır; karşı taraf StreamReader ile satır satır okur.
    /// </summary>
    public sealed class MesajKanali : IDisposable
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            // Türkçe harfler \uXXXX kodlarına çevrilmeden gönderilsin.
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            // Mesaj türü sayı yerine adıyla yazılsın ("Tur":"Genel"); okunurken sayılar da kabul edilir.
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly TcpClient baglanti;
        private readonly StreamReader okuyucu;
        private readonly StreamWriter yazici;

        // Aynı anda iki iş parçacığı yazarsa satırlar birbirine karışmasın.
        private readonly SemaphoreSlim yazmaKilidi = new SemaphoreSlim(1, 1);

        private int kapatildi;

        public MesajKanali(TcpClient baglanti)
        {
            this.baglanti = baglanti;
            NetworkStream akis = baglanti.GetStream();
            UTF8Encoding utf8 = new UTF8Encoding(false);
            okuyucu = new StreamReader(akis, utf8);
            yazici = new StreamWriter(akis, utf8) { AutoFlush = false, NewLine = "\n" };
        }

        /// <summary>Karşı tarafın "adres:port" bilgisi.</summary>
        public string UzakAdres
        {
            get
            {
                try
                {
                    return baglanti.Client.RemoteEndPoint?.ToString() ?? "?";
                }
                catch (ObjectDisposedException)
                {
                    return "?";
                }
            }
        }

        public async Task GonderAsync(Mesaj mesaj)
        {
            string satir = JsonSerializer.Serialize(mesaj, JsonAyarlari);

            await yazmaKilidi.WaitAsync().ConfigureAwait(false);
            try
            {
                await yazici.WriteLineAsync(satir).ConfigureAwait(false);
                await yazici.FlushAsync().ConfigureAwait(false);
            }
            finally
            {
                yazmaKilidi.Release();
            }
        }

        /// <summary>
        /// Sıradaki mesajı okur. Karşı taraf bağlantıyı düzgünce kapattıysa null döner.
        /// Satır geçerli bir mesaj değilse GecersizMesajException, bağlantı koptuysa IOException fırlatır.
        /// </summary>
        public async Task<Mesaj?> AlAsync()
        {
            string? satir = await okuyucu.ReadLineAsync().ConfigureAwait(false);
            if (satir == null)
                return null;

            try
            {
                Mesaj? mesaj = JsonSerializer.Deserialize<Mesaj>(satir, JsonAyarlari);
                if (mesaj == null)
                    throw new GecersizMesajException("Boş mesaj alındı.", null);

                mesaj.Gonderen = mesaj.Gonderen ?? "";
                mesaj.Alici = mesaj.Alici ?? "";
                mesaj.Metin = mesaj.Metin ?? "";
                mesaj.Kullanicilar = mesaj.Kullanicilar ?? new System.Collections.Generic.List<string>();
                return mesaj;
            }
            catch (JsonException ex)
            {
                throw new GecersizMesajException("Geçersiz mesaj alındı.", ex);
            }
        }

        /// <summary>Bağlantıyı kapatır; bekleyen okuma işlemi hata ile sonlanır. Birden çok kez çağrılabilir.</summary>
        public void Kapat()
        {
            if (Interlocked.Exchange(ref kapatildi, 1) == 1)
                return;

            try
            {
                baglanti.Close();
            }
            catch (SocketException)
            {
                // Zaten kopmuş bir bağlantı kapatılırken hata verebilir; yok sayılır.
            }
        }

        public void Dispose()
        {
            Kapat();
            yazmaKilidi.Dispose();
        }
    }
}
