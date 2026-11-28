# YMH219 · Speech-to-Text ve Text-to-Speech Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi (6. Ödev) kapsamında
geliştirilmiş, ses ve metin arasında **çift yönlü** dönüşüm yapan bir Windows Forms
uygulamasıdır. Kullanıcı yazdığı metni sesli okutabilir (Text-to-Speech) ve
mikrofondan gelen konuşmayı metne çevirebilir (Speech-to-Text).

## Kullanılan Teknoloji / NuGet Paketleri

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- **`System.Speech`** NuGet paketi
  - `System.Speech.Synthesis.SpeechSynthesizer` (TTS)
  - `System.Speech.Recognition.SpeechRecognitionEngine` + `DictationGrammar` (STT)

> `System.Speech` yalnızca **Windows** üzerinde çalışır; Windows'un yerleşik
> konuşma altyapısını kullanır.

## Kurulum ve Çalıştırma Adımları

1. `YMH219-SpeechApp.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK gerekir).
2. İlk derlemede `System.Speech` paketi NuGet'ten otomatik geri yüklenir.
3. Konuşma tanıma (STT) için Windows'ta ilgili **dil / konuşma paketi** kurulu
   olmalıdır: *Ayarlar → Saat ve Dil → Konuşma*. Bir **mikrofon** bağlı olmalıdır.
4. `F5` ile çalıştırın.

```bash
dotnet run --project YMH219-SpeechApp.csproj
```

## Uygulamanın Temel Özellikleri

**Text-to-Speech (Metin → Konuşma)**
- `RichTextBox` içindeki metin sesli okutulur.
- **Seslendir (Başlat)**, **Duraklat/Devam Et**, **Durdur** ve **Temizle** işlevleri.
- **Bonus:** ses seçimi (`ComboBox`) ve konuşma hızı (`TrackBar`, -10…+10).

**Speech-to-Text (Konuşma → Metin)**
- Mikrofondan alınan konuşma metin alanına aktarılır.
- **Dinle (Başlat)**, **Durdur**, **Temizle** ve **.txt Kaydet** işlevleri.
- Mikrofona/servise erişilemediğinde anlaşılır bir hata mesajı gösterilir.
- **Bonus:** tanınan her ifade zaman damgasıyla listelenir; metin `.txt`'ye kaydedilebilir.

**Genel**
- Üstteki durum çubuğu hangi işlemin aktif olduğunu (Seslendiriliyor / Dinleniyor /
  Hazır) renkli olarak gösterir.

## Sınıf Tasarımı

| Sınıf | Sorumluluk |
|-------|------------|
| `TextToSpeechService` | `SpeechSynthesizer` sarmalayıcısı: seslendirme, duraklat/devam, hız, ses |
| `SpeechToTextService` | `SpeechRecognitionEngine` sarmalayıcısı: dinleme, tanıma, hata bildirimi |
| `MainForm` | Arayüz, olay yönetimi ve kullanıcı geri bildirimi |

> Konuşma tanıma olayları arka plan iş parçacığından geldiği için arayüz
> güncellemeleri `BeginInvoke` ile UI iş parçacığına aktarılır. Servis sınıfları
> `IDisposable` uygular ve form kapanırken kaynaklar serbest bırakılır.

## Ekran Görüntüleri

| Metin seslendirme | Konuşma tanıma |
|---|---|
| ![Metin seslendirme](screenshots/tts.png) | ![Konuşma tanıma](screenshots/stt.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- `System.Speech` platform olarak yalnızca Windows'u destekler.
- Konuşma tanımanın doğruluğu, sistemde kurulu dil paketine ve mikrofon kalitesine bağlıdır.
- Türkçe tanıma için Windows'ta Türkçe konuşma paketi kurulu olmalıdır; kurulu
  değilse uygulama hatayı kullanıcıya bildirir.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Sefa Kozan
- **Öğrenci No:** 250541057
