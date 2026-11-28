using System.Globalization;
using System.Speech.Recognition;

namespace YMH219_SpeechApp;

/// <summary>
/// Mikrofondan alınan konuşmayı metne dönüştüren servis (Speech-to-Text).
/// Mikrofon veya tanıma altyapısı yoksa <see cref="ErrorOccurred"/> ile bildirilir.
/// </summary>
public sealed class SpeechToTextService : IDisposable
{
    private SpeechRecognitionEngine? _engine;

    public bool IsListening { get; private set; }

    /// <summary>Tam bir ifade tanındığında, tanınan metinle tetiklenir.</summary>
    public event Action<string>? Recognized;

    /// <summary>Kısmi (anlık) tanıma sonucu tetiklenir.</summary>
    public event Action<string>? Hypothesized;

    /// <summary>Mikrofon/servis hatası tetiklenir.</summary>
    public event Action<string>? ErrorOccurred;

    /// <summary>
    /// Dinlemeyi başlatır. İlk çağrıda tanıma motorunu kurar.
    /// Hata durumunda <see cref="ErrorOccurred"/> tetiklenir ve dinleme başlamaz.
    /// </summary>
    public void Start()
    {
        try
        {
            _engine ??= CreateEngine();
            _engine.RecognizeAsync(RecognizeMode.Multiple);
            IsListening = true;
        }
        catch (Exception ex)
        {
            IsListening = false;
            ErrorOccurred?.Invoke(ex.Message);
        }
    }

    private SpeechRecognitionEngine CreateEngine()
    {
        // Önce sistem dili, bulunamazsa varsayılan tanıyıcı kullanılır.
        SpeechRecognitionEngine engine;
        try
        {
            engine = new SpeechRecognitionEngine(CultureInfo.CurrentCulture);
        }
        catch
        {
            engine = new SpeechRecognitionEngine();
        }

        engine.SetInputToDefaultAudioDevice(); // mikrofon yoksa burada hata fırlatır
        engine.LoadGrammar(new DictationGrammar());

        engine.SpeechRecognized += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Result?.Text))
            {
                Recognized?.Invoke(e.Result!.Text);
            }
        };
        engine.SpeechHypothesized += (_, e) =>
            Hypothesized?.Invoke(e.Result.Text);
        engine.RecognizeCompleted += (_, e) =>
        {
            if (e.Error is not null)
            {
                ErrorOccurred?.Invoke(e.Error.Message);
            }
        };

        return engine;
    }

    public void Stop()
    {
        try { _engine?.RecognizeAsyncStop(); }
        catch { /* yoksay */ }
        IsListening = false;
    }

    public void Dispose()
    {
        Stop();
        _engine?.Dispose();
    }
}
