using System.IO.Compression;
using System.Text.Json;
using NAudio.Wave;
using Vosk;

namespace YMH219_SpeechApp;

/// <summary>
/// Mikrofondan alınan konuşmayı metne dönüştüren servis (Speech-to-Text).
/// Tanıma, Vosk kütüphanesi ve Türkçe dil modeliyle tamamen çevrimdışı yapılır;
/// mikrofon sesi NAudio ile 16 kHz mono olarak alınır.
/// Mikrofon, model veya tanıma hatası <see cref="ErrorOccurred"/> ile bildirilir.
/// </summary>
public sealed class SpeechToTextService : IDisposable
{
    public const string ModelName = "vosk-model-small-tr-0.3";
    private const string ModelUrl = "https://alphacephei.com/vosk/models/" + ModelName + ".zip";
    private const float SampleRate = 16000f;

    private readonly object _sync = new();
    private Model? _model;
    private VoskRecognizer? _recognizer;
    private WaveInEvent? _waveIn;

    public bool IsListening { get; private set; }

    /// <summary>Tam bir ifade tanındığında, tanınan metinle tetiklenir.</summary>
    public event Action<string>? Recognized;

    /// <summary>Konuşma sürerken kısmi (anlık) tanıma sonucuyla tetiklenir.</summary>
    public event Action<string>? Hypothesized;

    /// <summary>Mikrofon/model/tanıma hatası tetiklenir.</summary>
    public event Action<string>? ErrorOccurred;

    /// <summary>Model indirme gibi uzun işlemlerde bilgi mesajı tetiklenir.</summary>
    public event Action<string>? StatusChanged;

    /// <summary>Modelin indirildiği klasör (%LOCALAPPDATA%\YMH219-SpeechApp\models).</summary>
    public static string ModelsFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-SpeechApp", "models");

    /// <summary>
    /// Dinlemeyi başlatır. İlk çağrıda Türkçe model yüklenir (yoksa bir kez indirilir).
    /// Hata durumunda <see cref="ErrorOccurred"/> tetiklenir ve dinleme başlamaz.
    /// </summary>
    public async Task StartAsync()
    {
        if (IsListening)
        {
            return;
        }

        try
        {
            if (WaveInEvent.DeviceCount == 0)
            {
                throw new InvalidOperationException("Bilgisayarda kayıt yapabilen bir mikrofon bulunamadı.");
            }

            if (_model == null)
            {
                string modelPath = await EnsureModelAsync();
                StatusChanged?.Invoke("Türkçe konuşma modeli yükleniyor...");
                Vosk.Vosk.SetLogLevel(-1);
                _model = await Task.Run(() => new Model(modelPath));
            }

            lock (_sync)
            {
                _recognizer?.Dispose();
                _recognizer = new VoskRecognizer(_model, SampleRate);
            }

            _waveIn = new WaveInEvent
            {
                WaveFormat = new WaveFormat((int)SampleRate, 16, 1),
                BufferMilliseconds = 100
            };
            _waveIn.DataAvailable += OnDataAvailable;
            _waveIn.RecordingStopped += OnRecordingStopped;
            _waveIn.StartRecording();
            IsListening = true;
        }
        catch (Exception ex)
        {
            CleanupWaveIn();
            IsListening = false;
            ErrorOccurred?.Invoke(ex.Message);
        }
    }

    public void Stop()
    {
        if (!IsListening)
        {
            return;
        }
        IsListening = false;

        try
        {
            _waveIn?.StopRecording();
        }
        catch
        {
            // Kayıt zaten durmuşsa yoksayılır.
        }
        CleanupWaveIn();

        // Durdurmadan hemen önce söylenen son cümle de metne eklenir.
        string last;
        lock (_sync)
        {
            last = _recognizer == null ? string.Empty : ReadText(_recognizer.FinalResult(), "text");
        }
        if (last.Length > 0)
        {
            Recognized?.Invoke(last);
        }
    }

    public void Dispose()
    {
        Stop();
        lock (_sync)
        {
            _recognizer?.Dispose();
            _recognizer = null;
        }
        _model?.Dispose();
        _model = null;
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        string text;
        bool isFinal;
        lock (_sync)
        {
            if (_recognizer == null || !IsListening)
            {
                return;
            }
            isFinal = _recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded);
            text = isFinal
                ? ReadText(_recognizer.Result(), "text")
                : ReadText(_recognizer.PartialResult(), "partial");
        }

        if (text.Length == 0)
        {
            return;
        }
        if (isFinal)
        {
            Recognized?.Invoke(text);
        }
        else
        {
            Hypothesized?.Invoke(text);
        }
    }

    private void OnRecordingStopped(object? sender, StoppedEventArgs e)
    {
        if (e.Exception != null)
        {
            IsListening = false;
            ErrorOccurred?.Invoke(e.Exception.Message);
        }
    }

    private void CleanupWaveIn()
    {
        if (_waveIn == null)
        {
            return;
        }
        _waveIn.DataAvailable -= OnDataAvailable;
        _waveIn.RecordingStopped -= OnRecordingStopped;
        _waveIn.Dispose();
        _waveIn = null;
    }

    /// <summary>
    /// Model klasörünü döndürür. Model uygulama klasöründe veya %LOCALAPPDATA% altında
    /// yoksa bir kez internetten indirilip açılır (~35 MB).
    /// </summary>
    private async Task<string> EnsureModelAsync()
    {
        string besideExe = Path.Combine(AppContext.BaseDirectory, "models", ModelName);
        if (Directory.Exists(besideExe))
        {
            return besideExe;
        }

        string target = Path.Combine(ModelsFolder, ModelName);
        if (Directory.Exists(target))
        {
            return target;
        }

        Directory.CreateDirectory(ModelsFolder);
        string zipPath = Path.Combine(ModelsFolder, ModelName + ".zip");

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
            using HttpResponseMessage response = await http.GetAsync(ModelUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            long? total = response.Content.Headers.ContentLength;
            await using (Stream source = await response.Content.ReadAsStreamAsync())
            await using (FileStream file = File.Create(zipPath))
            {
                var buffer = new byte[81920];
                long done = 0;
                int lastPercent = -1;
                int read;
                while ((read = await source.ReadAsync(buffer)) > 0)
                {
                    await file.WriteAsync(buffer.AsMemory(0, read));
                    done += read;
                    int percent = total > 0 ? (int)(done * 100 / total.Value) : -1;
                    if (percent != lastPercent)
                    {
                        lastPercent = percent;
                        StatusChanged?.Invoke(percent >= 0
                            ? $"Türkçe konuşma modeli indiriliyor... %{percent}"
                            : $"Türkçe konuşma modeli indiriliyor... {done / (1024 * 1024)} MB");
                    }
                }
            }

            StatusChanged?.Invoke("Türkçe konuşma modeli açılıyor...");
            await Task.Run(() => ZipFile.ExtractToDirectory(zipPath, ModelsFolder, overwriteFiles: true));
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                "Türkçe konuşma modeli indirilemedi. İnternet bağlantınızı kontrol edin.\n" + ex.Message, ex);
        }
        finally
        {
            if (File.Exists(zipPath))
            {
                File.Delete(zipPath);
            }
        }

        if (!Directory.Exists(target))
        {
            throw new InvalidOperationException("Türkçe konuşma modeli açılamadı: " + target);
        }
        return target;
    }

    /// <summary>Vosk'un JSON sonucundan ("text" veya "partial") metni okur.</summary>
    private static string ReadText(string json, string property)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        return doc.RootElement.TryGetProperty(property, out JsonElement value)
            ? value.GetString()?.Trim() ?? string.Empty
            : string.Empty;
    }
}
