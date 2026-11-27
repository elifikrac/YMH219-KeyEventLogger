# YMH219 - Key Event Logger (Eğitsel)

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen, klavye olaylarının nasıl yakalandığını gösteren eğitsel bir Windows Forms uygulaması. Uygulama **yalnızca kendi penceresi aktifken** basılan tuşları zaman bilgisiyle listeler ve istenirse yerel bir .txt dosyasına kaydeder.

## Kullanılan Teknolojiler
- C# / .NET 10.0
- Windows Forms (KeyDown ve KeyUp olayları, ListBox, TextBox, Button, Label)
- System.IO (StreamWriter ile dosyaya yazma)
- Visual Studio 2022
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/elifikrac/YMH219-KeyEventLogger.git`
   (veya GitHub'da **Code → Download ZIP**)
2. `KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.
4. **Başlat** butonuna basın ve deneme alanına yazı yazın.

## Temel Özellikler
- Pencere aktifken basılan ve bırakılan tuşların adı ve zamanı ListBox'ta gösterilir.
- **Başlat / Durdur** butonları ile kayıt kontrol edilir.
- **Temizle** butonu ile ekrandaki kayıtlar silinir.
- **.txt Olarak Kaydet** ile kayıtlar yerel bir metin dosyasına yazılır.
- Üstteki gösterge kayıt durumunu renkli olarak gösterir (yeşil: açık, kırmızı: kapalı).
- Dosya kaydedilemezse kullanıcıya hata mesajı gösterilir.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `KeyLogEntry` | Tek bir tuş kaydı (zaman, olay türü, tuş adı); `ToString()` ile kayıt formatını üretir |
| `KeyRecorder` | Kayıt durumunu ve kayıt listesini (ArrayList) yönetir; indeksleyici ile kayıtlara erişim |
| `LogFileWriter` | Kayıtları StreamWriter ile .txt dosyasına yazar |
| `Form1` | Arayüz, KeyDown/KeyUp olayları ve buton işlemleri |

## Ekran Görüntüleri
**Kayıt sırasında**

![Kayıt ekranı](screenshots/kayit.png)

**Dosyaya kaydetme**

![Dosyaya kaydetme](screenshots/kaydetme.png)

## Kapsam ve Güvenlik Sınırı
Bu uygulama gerçek bir sistem keylogger'ı **değildir**. Yalnızca kendi penceresi odaktayken olay yakalar. Global klavye dinleme, arka planda gizli çalışma, otomatik başlatma, parola yakalama, başka uygulamalardan veri toplama veya ağ üzerinden veri gönderme yapılmaz.

## Bilinen Sınırlamalar / Geliştirme Notları
- Dosya, uygulamanın çalıştığı klasöre (`bin\Debug\net8.0-windows`) kaydedilir.
- Tuş istatistikleri ve tarih aralığına göre filtreleme eklenmemiştir.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra Çakmak
- **Öğrenci No:** 250541010