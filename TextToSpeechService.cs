using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace YMH219_SpeechApp;

/// <summary>Seslendirmenin anlık durumu.</summary>
public enum SpeechState
{
    Ready,
    Speaking,
    Paused
}

/// <summary>
/// Metni sese dönüştüren servis (Text-to-Speech).
/// Windows'un <c>Windows.Media.SpeechSynthesis</c> API'sini kullanır; bu API sistemde kurulu
/// Türkçe sesleri (ör. "Microsoft Tolga") de listeler. Üretilen ses <see cref="MediaPlayer"/>
/// ile çalınır; böylece duraklatma ve devam ettirme desteklenir.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synth = new();
    private readonly MediaPlayer _player = new();
    private readonly List<VoiceInformation> _voices;
    private SpeechSynthesisStream? _currentStream;
    private int _rate;

    /// <summary>Seslendirme durumu değiştiğinde (Speaking/Paused/Ready) tetiklenir.</summary>
    public event Action<SpeechState>? StateChanged;

    public TextToSpeechService()
    {
        // Türkçe sesler listenin başına alınır ve varsayılan olarak seçilir.
        _voices = SpeechSynthesizer.AllVoices
            .OrderByDescending(IsTurkish)
            .ThenBy(v => v.DisplayName)
            .ToList();

        VoiceInformation? turkish = _voices.FirstOrDefault(IsTurkish);
        if (turkish != null)
        {
            _synth.Voice = turkish;
        }

        _player.AutoPlay = false;
        _player.MediaEnded += (_, _) => SetState(SpeechState.Ready);
        _player.MediaFailed += (_, _) => SetState(SpeechState.Ready);
    }

    public SpeechState State { get; private set; } = SpeechState.Ready;

    /// <summary>Sistemde en az bir Türkçe ses kurulu mu?</summary>
    public bool HasTurkishVoice => _voices.Any(IsTurkish);

    /// <summary>Seçili sesin listedeki sırası.</summary>
    public int SelectedVoiceIndex => _voices.FindIndex(v => v.Id == _synth.Voice.Id);

    /// <summary>Konuşma hızı (-10 .. +10). 0 normal hızdır.</summary>
    public int Rate
    {
        get => _rate;
        set
        {
            _rate = Math.Clamp(value, -10, 10);
            // -10 → 0.5x, 0 → 1x, +10 → 3x
            _synth.Options.SpeakingRate = _rate >= 0 ? 1.0 + _rate * 0.2 : 1.0 + _rate * 0.05;
        }
    }

    /// <summary>Kurulu seslerin "Ad (dil)" biçimindeki listesi.</summary>
    public IReadOnlyList<string> GetVoiceNames() =>
        _voices.Select(v => $"{v.DisplayName} ({v.Language})").ToList();

    public void SelectVoice(int index)
    {
        if (index >= 0 && index < _voices.Count)
        {
            _synth.Voice = _voices[index];
        }
    }

    /// <summary>Metni seslendirir. Önceki seslendirme varsa durdurulur.</summary>
    public async Task SpeakAsync(string text)
    {
        Stop();
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        SpeechSynthesisStream stream = await _synth.SynthesizeTextToStreamAsync(text);
        _currentStream = stream;
        _player.Source = MediaSource.CreateFromStream(stream, stream.ContentType);
        _player.Play();
        SetState(SpeechState.Speaking);
    }

    public void Pause()
    {
        if (State == SpeechState.Speaking)
        {
            _player.Pause();
            SetState(SpeechState.Paused);
        }
    }

    public void Resume()
    {
        if (State == SpeechState.Paused)
        {
            _player.Play();
            SetState(SpeechState.Speaking);
        }
    }

    public void Stop()
    {
        _player.Pause();
        _player.Source = null;
        _currentStream?.Dispose();
        _currentStream = null;
        SetState(SpeechState.Ready);
    }

    public void Dispose()
    {
        _player.Dispose();
        _currentStream?.Dispose();
        _synth.Dispose();
    }

    private void SetState(SpeechState state)
    {
        if (State == state)
        {
            return;
        }
        State = state;
        StateChanged?.Invoke(state);
    }

    private static bool IsTurkish(VoiceInformation voice) =>
        voice.Language.StartsWith("tr", StringComparison.OrdinalIgnoreCase);
}
