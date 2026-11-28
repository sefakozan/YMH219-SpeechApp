using System.Speech.Synthesis;

namespace YMH219_SpeechApp;

/// <summary>
/// Metni sese dönüştüren servis (Text-to-Speech).
/// <see cref="SpeechSynthesizer"/> kaynağını sarmalar ve güvenli şekilde serbest bırakır.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synth = new();

    /// <summary>Sentezleyicinin durumu değiştiğinde (Speaking/Paused/Ready) tetiklenir.</summary>
    public event Action<SynthesizerState>? StateChanged;

    public TextToSpeechService()
    {
        _synth.SetOutputToDefaultAudioDevice();
        _synth.StateChanged += (_, e) => StateChanged?.Invoke(e.State);
    }

    public SynthesizerState State => _synth.State;

    /// <summary>Konuşma hızı (-10 .. +10).</summary>
    public int Rate
    {
        get => _synth.Rate;
        set => _synth.Rate = Math.Clamp(value, -10, 10);
    }

    /// <summary>Kurulu ve etkin seslerin adlarını döndürür.</summary>
    public IReadOnlyList<string> GetVoiceNames() =>
        _synth.GetInstalledVoices()
              .Where(v => v.Enabled)
              .Select(v => v.VoiceInfo.Name)
              .ToList();

    /// <summary>Verilen sesi seçer; ses bulunamazsa sessizce varsayılanda kalır.</summary>
    public void SelectVoice(string name)
    {
        try { _synth.SelectVoice(name); }
        catch { /* uygun ses yoksa varsayılan kullanılır */ }
    }

    /// <summary>Metni asenkron olarak seslendirir. Önceki konuşmayı iptal eder.</summary>
    public void Speak(string text)
    {
        _synth.SpeakAsyncCancelAll();
        if (!string.IsNullOrWhiteSpace(text))
        {
            _synth.SpeakAsync(text);
        }
    }

    public void Pause()
    {
        if (_synth.State == SynthesizerState.Speaking)
        {
            _synth.Pause();
        }
    }

    public void Resume()
    {
        if (_synth.State == SynthesizerState.Paused)
        {
            _synth.Resume();
        }
    }

    public void Stop() => _synth.SpeakAsyncCancelAll();

    public void Dispose() => _synth.Dispose();
}
