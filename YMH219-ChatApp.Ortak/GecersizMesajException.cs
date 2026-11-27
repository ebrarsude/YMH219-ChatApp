using System;

namespace YMH219_ChatApp.Ortak
{
    /// <summary>Karşı taraftan çözümlenemeyen (geçerli JSON olmayan) bir satır geldi.</summary>
    public class GecersizMesajException : Exception
    {
        public GecersizMesajException(string mesaj, Exception? icHata)
            : base(mesaj, icHata)
        {
        }
    }
}
