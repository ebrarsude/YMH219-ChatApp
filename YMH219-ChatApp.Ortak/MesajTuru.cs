namespace YMH219_ChatApp.Ortak
{
    /// <summary>Sunucu ile istemci arasında gidip gelen mesajların türleri.</summary>
    public enum MesajTuru
    {
        /// <summary>İstemci → sunucu: bu kullanıcı adıyla sohbete katılmak istiyorum.</summary>
        Katil,

        /// <summary>Sunucu → istemci: katılım kabul edildi.</summary>
        KatilimOnay,

        /// <summary>Sunucu → istemci: katılım reddedildi (Metin alanında neden yazar).</summary>
        KatilimRed,

        /// <summary>Herkese giden sohbet mesajı.</summary>
        Genel,

        /// <summary>Yalnızca bir kullanıcıya giden özel mesaj.</summary>
        Ozel,

        /// <summary>Sunucunun bilgi mesajı (biri katıldı, ayrıldı, duyuru vb.).</summary>
        Bilgi,

        /// <summary>Sunucu → istemci: çevrimiçi kullanıcıların güncel listesi.</summary>
        KullaniciListesi,

        /// <summary>İstemci → sunucu: sohbetten ayrılıyorum.</summary>
        Ayril
    }
}
