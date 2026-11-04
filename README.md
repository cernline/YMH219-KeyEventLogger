# YMH219-KeyEventLogger

Windows Forms ile yapılmış basit bir tuş olayı kaydedici. Program penceresi açıkken basılan tuşlar, basıldığı tarih ve saatle birlikte listeye yazılıyor. Kayıt Başlat ve Durdur butonlarıyla kontrol ediliyor, istenirse kayıtlar .txt dosyasına kaydediliyor.

Program sadece kendi penceresi aktifken çalışıyor. Başka programlarda basılan tuşları görmüyor, arka planda çalışmıyor ve kayıtları hiçbir yere göndermiyor.

YMH219 Nesne Tabanlı Programlama dersi ödevi olarak hazırlandı.

## Kullanılan Teknolojiler

- C#
- .NET 8 (Windows Forms)
- Visual Studio 2022
- NuGet paketi kullanılmadı.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/cernline/YMH219-KeyEventLogger.git
   ```
2. `KeyEventLogger.sln` dosyasını Visual Studio ile açın.
3. F5 ile çalıştırın.

Komut satırından çalıştırmak için (.NET 8 SDK gerekli):
```
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

## Özellikler

- Form üzerindeki KeyDown olayı ile basılan tuş yakalanıyor (`KeyPreview` açık)
- Her kayıt tarih, saat ve tuş adıyla listeye ekleniyor
- Başlat ve Durdur butonları ile kayıt açılıp kapatılıyor, durum etiketi yeşil/kırmızı gösteriliyor
- Temizle butonu ile liste boşaltılıyor
- Kaydet butonu ile kayıtlar seçilen .txt dosyasına satır satır yazılıyor
- Toplam tuş sayısı ve en sık basılan tuş gösteriliyor

Sınıflar:

| Sınıf | Görevi |
|---|---|
| `KeyLogEntry` | Tek bir kaydın tuş adı ve zamanı, listede görünen satır biçimi |
| `KeyLogger` | Kayıt listesi, kaydın açık/kapalı durumu, ekleme, temizleme, dosyaya kaydetme ve istatistik |
| `Form1` | Butonlar, liste ve klavye olayı; KeyLogger sınıfını kullanıyor |

## Ekran Görüntüleri

Kayıt açıkken:

![Kayıt açık](screenshots/kayit.png)

Kayıt durdurulduğunda:

![Durduruldu](screenshots/durduruldu.png)

## Bilinen Sınırlamalar

- Sadece program penceresi aktifken basılan tuşlar kaydediliyor.
- Ctrl+C gibi kısayollar iki ayrı satır olarak görünüyor (`ControlKey` ve `C`).
- Bir tuş basılı tutulduğunda tekrar eden her olay ayrı satır olarak ekleniyor.
- Tuş adları .NET'teki `Keys` adlarıyla yazılıyor (örneğin `Space`, `Enter`, `Left`), Türkçe karakterler ayrı tuş adı olarak görünebiliyor.
- En sık basılan tuşlarda eşitlik olursa o sayıya ilk ulaşan tuş gösteriliyor.
- Kayıtlar sadece program açıkken bellekte tutuluyor; Kaydet ile dosyaya yazılmazsa program kapanınca siliniyor.

## Geliştirici

Ceren Çam – 250541073
