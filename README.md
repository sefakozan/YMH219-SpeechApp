# SpeechApp — Türkçe Metin Okuma ve Konuşma Tanıma

**YMH219 Nesne Tabanlı Programlama  ·  4. Ödev  ·  C# / .NET 8  ·  Windows Forms**

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi (4. Ödev) kapsamında
geliştirilmiş, ses ve metin arasında **çift yönlü** dönüşüm yapan bir Windows Forms
uygulamasıdır. Kullanıcı yazdığı metni sesli okutabilir (Text-to-Speech) ve
mikrofondan gelen konuşmayı metne çevirebilir (Speech-to-Text).

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 8 (`net8.0-windows10.0.19041.0`)
- Windows Forms
- **Text-to-Speech:** `Windows.Media.SpeechSynthesis` (Windows 10/11 konuşma API'si)
  - Sistemde kurulu **Türkçe sesi** (ör. *Microsoft Tolga*) otomatik seçer.
  - Ses, `Windows.Media.Playback.MediaPlayer` ile çalınır (duraklat / devam et).
- **Speech-to-Text:** [`Vosk`](https://alphacephei.com/vosk/) NuGet paketi + Türkçe dil modeli
  (`vosk-model-small-tr-0.3`), tamamen **çevrimdışı** tanıma
- **`NAudio`** NuGet paketi — mikrofondan 16 kHz mono ses kaydı

> Eski `System.Speech` kütüphanesinde Türkçe konuşma tanıyıcısı bulunmadığı ve yalnızca
> İngilizce sesler göründüğü için Türkçe destekli bu API/kütüphaneler tercih edilmiştir.

## Kurulum ve Çalıştırma

1. `YMH219-SpeechApp.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK gerekir).
2. İlk derlemede `Vosk` ve `NAudio` paketleri NuGet'ten otomatik geri yüklenir.
3. Türkçe seslendirme için Windows'ta Türkçe ses kurulu olmalıdır:
   *Ayarlar → Saat ve dil → Konuşma → Ses ekle → Türkçe*. (Türkçe Windows'ta genellikle hazır gelir.)
4. Konuşma tanıma için bir **mikrofon** bağlı ve *Ayarlar → Gizlilik → Mikrofon* izni açık olmalıdır.
5. `F5` ile çalıştırın. **Dinle** butonuna ilk basışta Türkçe dil modeli (~35 MB) bir kez
   indirilir ve `%LOCALAPPDATA%\YMH219-SpeechApp\models` klasörüne açılır.

> Model, internet olmayan bir bilgisayarda kullanılacaksa
> [vosk-model-small-tr-0.3.zip](https://alphacephei.com/vosk/models/vosk-model-small-tr-0.3.zip)
> dosyası indirilip uygulama klasöründe `models\vosk-model-small-tr-0.3` olarak açılabilir.

```bash
dotnet run --project YMH219-SpeechApp.csproj
```

## Temel Özellikler

**Text-to-Speech (Metin → Konuşma)**
- `RichTextBox` içindeki metin, varsa **Türkçe sesle** doğal telaffuzla okutulur.
- **Seslendir (Başlat)**, **Duraklat/Devam Et**, **Durdur** ve **Temizle** işlevleri.
- **Bonus:** ses seçimi (`ComboBox`) ve konuşma hızı (`TrackBar`, -10…+10).

**Speech-to-Text (Konuşma → Metin)**
- Mikrofondan alınan **Türkçe** konuşma metin alanına aktarılır; konuşma sürerken
  anlık (kısmi) sonuç durum çubuğunda gösterilir.
- **Dinle (Başlat)**, **Durdur**, **Temizle** ve **.txt Kaydet** işlevleri.
- Mikrofona/servise erişilemediğinde anlaşılır bir hata mesajı gösterilir.
- **Bonus:** tanınan her ifade zaman damgasıyla listelenir; metin `.txt`'ye kaydedilebilir.

**Genel**
- Üstteki durum çubuğu hangi işlemin aktif olduğunu (Seslendiriliyor / Dinleniyor /
  Hazır) renkli olarak gösterir.

## Sınıf Tasarımı

| Sınıf | Sorumluluk |
|-------|------------|
| `TextToSpeechService` | `Windows.Media.SpeechSynthesis` + `MediaPlayer`: seslendirme, duraklat/devam, hız, ses seçimi |
| `SpeechToTextService` | `NAudio` ile mikrofon kaydı, `Vosk` ile çevrimdışı Türkçe tanıma, model indirme ve hata bildirimi |
| `MainForm` | Arayüz, olay yönetimi ve kullanıcı geri bildirimi |

> Ses kaydı ve oynatma olayları arka plan iş parçacığından geldiği için arayüz
> güncellemeleri `BeginInvoke` ile UI iş parçacığına aktarılır. Servis sınıfları
> `IDisposable` uygular ve form kapanırken kaynaklar serbest bırakılır.

## Ekran Görüntüleri

| Uygulama ekranı | Türkçe seslendirme |
|---|---|
| ![Uygulama ekranı](screenshots/spechapp.png) | ![Türkçe seslendirme](screenshots/seslendirme.png) |

## Bilinen Sınırlamalar ve Geliştirme Notları

- Uygulama yalnızca Windows 10 (1809) ve üzeri sürümlerde çalışır.
- Vosk'un yerel kütüphanesi yalnızca x64 için yayımlandığından proje `x64` olarak derlenir;
  ARM işlemcili Windows'ta x64 emülasyonuyla çalışır.
- Küçük Türkçe model hızlıdır ancak doğruluğu mikrofon kalitesine ve ortam gürültüsüne bağlıdır.
- Türkçe ses kurulu değilse seslendirme sistemdeki diğer seslerle yapılır ve durum çubuğunda uyarı gösterilir.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Sefa Kozan
- **Öğrenci No:** 250541057
