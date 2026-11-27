using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace YMH219_ChatApp.Sunucu
{
    /// <summary>Sunucunun dinleyebileceği bir adres seçeneği (açılır listede gösterilir).</summary>
    public sealed class AdresSecenegi
    {
        public AdresSecenegi(string aciklama, IPAddress adres)
        {
            Aciklama = aciklama;
            Adres = adres;
        }

        public string Aciklama { get; }

        public IPAddress Adres { get; }

        public override string ToString()
        {
            return Aciklama;
        }

        /// <summary>Seçilen dinleme adresine göre istemcilerin sunucuya hangi adresle bağlanabileceğini açıklar.</summary>
        public static string ErisimBilgisi(IPAddress dinlenen, IList<IPAddress> yerelAdresler)
        {
            if (IPAddress.IsLoopback(dinlenen))
                return "Yalnızca bu bilgisayardaki istemciler bağlanabilir: 127.0.0.1";

            if (!dinlenen.Equals(IPAddress.Any))
                return "İstemciler yalnızca bu adresle bağlanabilir: " + dinlenen + " (aynı bilgisayarda da bu adres yazılmalı)";

            return yerelAdresler.Count == 0
                ? "Bu bilgisayarın yerel ağ adresi bulunamadı; aynı bilgisayarda 127.0.0.1 kullanılabilir."
                : "İstemciler bu adreslerden bağlanabilir: " + string.Join(", ", yerelAdresler) + " (aynı bilgisayarda 127.0.0.1)";
        }

        /// <summary>Bu bilgisayarın etkin ağ kartlarındaki IPv4 adresleri (127.0.0.1 hariç).</summary>
        public static List<IPAddress> YerelIPv4Adresleri()
        {
            List<IPAddress> adresler = new List<IPAddress>();
            try
            {
                foreach (NetworkInterface kart in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (kart.OperationalStatus != OperationalStatus.Up || kart.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    foreach (UnicastIPAddressInformation bilgi in kart.GetIPProperties().UnicastAddresses)
                    {
                        if (bilgi.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(bilgi.Address))
                            adresler.Add(bilgi.Address);
                    }
                }
            }
            catch (NetworkInformationException)
            {
                // Ağ bilgisi alınamazsa liste boş kalır; "tüm ağ arayüzleri" seçeneği yine kullanılabilir.
            }

            return adresler.Distinct().ToList();
        }

        /// <summary>Açılır listede gösterilecek seçenekler.</summary>
        public static List<AdresSecenegi> Secenekler()
        {
            List<AdresSecenegi> secenekler = new List<AdresSecenegi>
            {
                new AdresSecenegi("Tüm ağ arayüzleri (yerel ağ)", IPAddress.Any),
                new AdresSecenegi("Yalnızca bu bilgisayar (127.0.0.1)", IPAddress.Loopback)
            };

            foreach (IPAddress adres in YerelIPv4Adresleri())
                secenekler.Add(new AdresSecenegi("Yalnızca " + adres, adres));

            return secenekler;
        }
    }
}
