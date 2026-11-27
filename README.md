# YMH219-ChatApp

TCP/IP ile haberleşen iki ayrı Windows Forms uygulamasından oluşan bir sohbet sistemi: **Sunucu** bağlantıları kabul edip mesajları dağıtır, **İstemci** kullanıcı adıyla sunucuya bağlanıp mesajlaşır. Aynı bilgisayarda birden fazla istemci açılabileceği gibi aynı yerel ağdaki farklı bilgisayarlardan da bağlanılabilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `TcpListener` (sunucu) ve `TcpClient` (istemci) ile TCP/IP iletişimi
- `StreamReader` / `StreamWriter` ile satır satır, UTF-8 veri aktarımı
- `System.Text.Json` ile mesajların JSON'a çevrilmesi
- `async` / `await` ile arayüzü dondurmayan ağ işlemleri; her istemci için ayrı dinleme görevi
- Harici NuGet paketi kullanılmamıştır.

## Çözümün Yapısı

| Proje | Türü | İçeriği |
|---|---|---|
| `YMH219-ChatApp.Sunucu` | Windows Forms uygulaması | Sunucu penceresi ve sunucu mantığı |
| `YMH219-ChatApp.Istemci` | Windows Forms uygulaması | İstemci penceresi ve bağlantı mantığı |
| `YMH219-ChatApp.Ortak` | Sınıf kitaplığı | İki uygulamanın paylaştığı mesaj sınıfı, mesaj türleri ve iletişim kanalı |

Sunucu ve istemci aynı protokolü kullansın diye mesajla ilgili bütün kod `Ortak` kitaplığında tek yerde durur; iki uygulama da bu projeye başvurur.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-ChatApp.git
   ```
2. `YMH219-ChatApp.sln` dosyasını Visual Studio ile açın.
3. Çözüm Gezgini'nde çözüme sağ tıklayın → **Başlangıç Projelerini Yapılandır** (*Configure Startup Projects*) → **Birden çok başlangıç projesi** (*Multiple startup projects*) seçeneğinde `YMH219-ChatApp.Sunucu` ve `YMH219-ChatApp.Istemci` için eylemi **Başlat** (*Start*) yapın.
4. **F5** ile çalıştırın; sunucu ve bir istemci penceresi birlikte açılır.
5. İkinci, üçüncü istemci için `YMH219-ChatApp.Istemci` projesine sağ tıklayın → **Hata Ayıkla** → **Yeni Örnek Başlat** (*Debug → Start New Instance*). Derlenmiş `YMH219-ChatApp.Istemci.exe` dosyası (`YMH219-ChatApp.Istemci\bin\Debug\net10.0-windows\`) doğrudan da birkaç kez açılabilir.

Komut satırından çalıştırmak için iki ayrı terminalde:

```bash
dotnet run --project YMH219-ChatApp.Sunucu
dotnet run --project YMH219-ChatApp.Istemci
```

Gereksinimler: Windows ve Visual Studio 2022 veya üstü (".NET masaüstü geliştirme" iş yükü, .NET 10 SDK).

## Kullanım

**Sunucu**

1. **Dinlenecek adres** listesinden seçim yapın: *Tüm ağ arayüzleri* başka bilgisayarların da bağlanmasına izin verir, *Yalnızca bu bilgisayar* yalnızca `127.0.0.1` üzerinden bağlantı kabul eder.
2. Portu girin (varsayılan **5757**) ve **Başlat**'a basın. Üst şeritteki gösterge yeşile döner ve *ÇALIŞIYOR :5757* yazar; bilgi çubuğu istemcilerin hangi adresle bağlanacağını gösterir.
3. Bağlanan istemciler soldaki tabloda kullanıcı adı, adres, bağlanma saati ve mesaj sayısıyla listelenir. Sağdaki günlükte katılma, ayrılma ve mesaj olayları saatleriyle görünür.
4. Alttaki kutuya yazıp **Duyuru Gönder** ile bütün istemcilere duyuru yapılır.
5. Tablodan bir istemci seçip **Seçili İstemciyi Sohbetten Çıkar** ile o kullanıcının bağlantısı kesilir.
6. **Durdur** bütün istemcilere "Sunucu kapatıldı." bildirimi gönderip bağlantıları kapatır.

**İstemci**

1. Sunucu adresini (aynı bilgisayarda `127.0.0.1`), portu ve kullanıcı adını yazıp **Bağlan**'a basın (kullanıcı adı kutusunda Enter da bağlanır).
2. Mesajı alttaki kutuya yazıp **Gönder**'e veya Enter'a basın. Kendi mesajlarınız sağda mavi, diğerlerinin mesajları solda gri balonlarda saatleriyle görünür; katılma/ayrılma bildirimleri ortada gösterilir.
3. Sağdaki **Çevrimiçi** listesinden bir kişi seçerseniz mesaj yalnızca ona gider (mor balon, *Özel → ad*). Herkese yazmak için **Herkes** satırını seçin. Mesaj kutusunun üstündeki *Alıcı:* yazısı mesajın kime gideceğini gösterir.
4. **Geçmişi Kaydet** sohbeti tarih-saatli satırlar hâlinde `.txt` dosyasına yazar.
5. **Bağlantıyı Kes** sohbetten ayrılır; pencere kapatılırken de sunucuya ayrıldığınız bildirilir.

**Farklı bilgisayarlardan bağlanmak için** sunucuda *Tüm ağ arayüzleri* seçili olmalı ve istemcilerde sunucunun bilgi çubuğunda yazan yerel ağ adresi (ör. `192.168.1.20`) kullanılmalıdır. Sunucu ilk kez başlatıldığında Windows Güvenlik Duvarı izin isteyebilir; **Özel ağlar** için izin verin.

## Özellikler

**Asgari gereksinimler**

- İstemci sunucuya kullanıcı adıyla bağlanır; mesaj gönderir ve alır.
- Bütün mesajlar arayüzde zaman bilgisiyle gösterilir.
- İstemcide **Bağlan**, **Gönder** ve **Bağlantıyı Kes** düğmeleri; bağlantı durumunu renkle gösteren gösterge (gri *BAĞLI DEĞİL*, turuncu *BAĞLANIYOR…*, yeşil *BAĞLI: ad*). Bağlı değilken mesaj kutusu ve **Gönder** kapalıdır.
- Sunucu bağlı istemcileri kullanıcı adı, adres ve bağlanma saatiyle listeler.
- Bağlantı hataları kullanıcıya anlaşılır biçimde bildirilir ve uygulama kapanmaz (bkz. *Hata Yönetimi*).

**İsteğe bağlı geliştirmeler**

- Birden fazla istemci aynı sohbete katılabilir; katılma ve ayrılma herkese duyurulur, çevrimiçi listesi her değişiklikte güncellenir.
- Özel mesaj: yalnızca seçilen kullanıcıya ve gönderene iletilir; içeriği sunucu günlüğüne yazılmaz, yalnızca "ali → Ayşe (özel mesaj)" kaydı düşülür.
- Sohbet geçmişi `.txt` dosyasına kaydedilebilir.

**Ek ayrıntılar**

- Aynı kullanıcı adı (büyük/küçük harf farkı gözetilmeden) ikinci kez kullanılamaz.
- Gönderenin adı sunucunun bildiği kimlikten alınır; bir istemci başkası adına mesaj gönderemez.
- Sunucudan duyuru gönderme ve istemciyi sohbetten çıkarma.
- Sunucu penceresinde bağlı istemci sayısı, iletilen mesaj sayısı ve çalışma süresi.
- Çalışan sunucu kapatılmak istendiğinde kaç istemcinin bağlı olduğu söylenerek onay istenir.

## İletişim Protokolü

Her mesaj, `Ortak` projesindeki `Mesaj` sınıfının JSON hâlidir ve tek satır olarak gönderilir (UTF-8, satır sonu ile biter). Bağlantının ilk mesajı istemcinin katılma isteğidir; sunucu bunu 5 saniye içinde onaylar ya da nedenini yazarak reddeder.

```text
istemci → {"Tur":"Katil","Gonderen":"ali", ...}
sunucu  → {"Tur":"KatilimOnay","Gonderen":"Sunucu","Alici":"ali","Metin":"Sohbete hoş geldin, ali!","Zaman":"2026-11-27T15:32:57+03:00","Kullanicilar":[]}
sunucu  → {"Tur":"Bilgi","Gonderen":"Sunucu","Alici":"","Metin":"ali sohbete katıldı.", ...}
sunucu  → {"Tur":"KullaniciListesi","Gonderen":"Sunucu", ... ,"Kullanicilar":["ali"]}
istemci → {"Tur":"Genel","Metin":"Merhaba!", ...}
sunucu  → {"Tur":"Genel","Gonderen":"ali","Alici":"","Metin":"Merhaba!","Zaman":"2026-11-27T15:32:57+03:00","Kullanicilar":[]}
```

| `Tur` | Yön | Anlamı |
|---|---|---|
| `Katil` | istemci → sunucu | Bu kullanıcı adıyla katılmak istiyorum |
| `KatilimOnay` / `KatilimRed` | sunucu → istemci | Katılım kabul edildi / reddedildi (neden `Metin`'de) |
| `Genel` | iki yönde | Herkese giden sohbet mesajı |
| `Ozel` | iki yönde | Yalnızca `Alici`'ya giden mesaj |
| `Bilgi` | sunucu → istemci | Katıldı, ayrıldı, duyuru gibi bildirimler |
| `KullaniciListesi` | sunucu → istemci | Çevrimiçi kullanıcıların güncel listesi |
| `Ayril` | istemci → sunucu | Sohbetten ayrılıyorum |

Mesajlar sunucu üzerinden dağıtılır; gönderen de kendi mesajını sunucudan dönen kopyayla görür. Böylece ekrandaki her mesaj sunucuya gerçekten ulaşmış olur ve saatler sunucunun saatidir.

## Hata Yönetimi

| Durum | Uygulamanın davranışı |
|---|---|
| Sunucu kapalı, adres veya port yanlış | "Sunucuya bağlanılamadı" uyarısı ve sohbet alanına açıklama; tekrar denenebilir |
| Sunucu 5 saniye içinde yanıt vermiyor | Bağlanma denemesi zaman aşımıyla sonlanır, kullanıcıya bildirilir |
| Kullanıcı adı kurala uymuyor | Bağlanmadan önce uyarılır: 3–20 karakter; harf, rakam, nokta, alt çizgi, tire |
| Kullanıcı adı başkası tarafından kullanılıyor | Sunucu reddeder, istemcide nedeni gösterilir |
| Bağlantı sohbet sırasında koptu / sunucu kapandı | Gösterge *BAĞLI DEĞİL*'e döner, "Bağlantı kesildi" uyarısı çıkar; uygulama açık kalır |
| Sunucunun portu başka bir uygulamada | "Port başka bir uygulama tarafından kullanılıyor" uyarısı; farklı port seçilebilir |
| 1000 karakterden uzun mesaj | Mesaj kutusu daha fazlasına izin vermez; sunucu da fazlasını keser |
| Hatalı veya JSON olmayan veri gönderen istemci | Sunucu yalnızca o bağlantıyı kapatır, diğer kullanıcılar etkilenmez |
| Çevrimdışı birine özel mesaj | Gönderene "çevrimiçi değil; özel mesaj iletilemedi" bilgisi döner |
| Geçmiş dosyası yazılamıyor | Hata mesajı gösterilir, sohbet sürer |

## Sınıf Yapısı

**YMH219-ChatApp.Ortak**

| Sınıf | Görevi |
|---|---|
| `Mesaj` | Ağ üzerinden gidip gelen mesaj; tür, gönderen, alıcı, metin, zaman ve kullanıcı listesi |
| `MesajTuru` | Mesaj türleri (yukarıdaki tablo) |
| `MesajKanali` | Bir TCP bağlantısı üzerinden JSON satırı yazar ve okur; eşzamanlı yazmaları sıraya koyar |
| `KullaniciAdiKurali` | Kullanıcı adının kurallara uyup uymadığını denetler |
| `ProtokolSabitleri` | Varsayılan port, zaman aşımı ve en uzun mesaj boyu |
| `GecersizMesajException` | Karşı taraftan çözülemeyen veri geldiğinde fırlatılır |

**YMH219-ChatApp.Sunucu**

| Sınıf | Görevi |
|---|---|
| `SohbetSunucusu` | `TcpListener` ile bağlantıları kabul eder, katılımı denetler, mesajları dağıtır, istemci çıkarır |
| `BagliIstemci` | Sunucuya bağlı tek bir kullanıcının bilgileri ve kanalı |
| `GunlukKaydi` | Sunucu günlüğündeki bir satır (zaman, tür, metin) |
| `AdresSecenegi` | Dinlenecek adres seçenekleri ve bu bilgisayarın yerel ağ adresleri |
| `SunucuFormu` | Sunucu penceresi |

**YMH219-ChatApp.Istemci**

| Sınıf | Görevi |
|---|---|
| `SohbetIstemcisi` | `TcpClient` ile bağlanır, katılır, mesaj gönderir, gelen mesajları olay olarak bildirir |
| `BaglantiHatasiException` | Bağlanma sırasında oluşan, kullanıcıya gösterilecek hata |
| `SohbetSatiri` | Ekranda ve geçmiş dosyasında gösterilen bir sohbet satırı |
| `SohbetGecmisi` | Sohbeti `.txt` dosyasına yazar |
| `MesajAkisi` | Mesajları balonlar hâlinde çizen kaydırılabilir denetim |
| `KullaniciListesiKutusu` | Çevrimiçi kullanıcıları baş harfli simgelerle gösteren liste |
| `IstemciFormu` | İstemci penceresi |

## Ekran Görüntüleri

![Sunucu penceresi: bağlı istemciler ve sunucu günlüğü](screenshots/sunucu.png)

![İstemci (ali): genel mesajlar ve Ayşe'den gelen özel mesaj](screenshots/istemci-ali.png)

![İstemci (Ayşe): aynı sohbetin diğer taraftan görünümü](screenshots/istemci-ayse.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Trafik şifrelenmez; uygulama güvenilir yerel ağlarda kullanılmak içindir.
- Kullanıcı adı dışında kimlik doğrulama (parola vb.) yoktur.
- Tek bir sohbet odası vardır; mesajlar sunucuda saklanmaz, sonradan bağlanan kullanıcı önceki mesajları görmez.
- İnternet üzerinden (farklı ağlardan) bağlanmak için modemde port yönlendirme gerekir; bu ödevde denenmemiştir.
- Yalnızca IPv4 adresleri listelenir


