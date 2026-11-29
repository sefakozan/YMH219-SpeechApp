using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp;

/// <summary>
/// Ses ve metin arasında çift yönlü dönüşüm yapan ana form.
/// Üst bölümde Text-to-Speech, alt bölümde Speech-to-Text yer alır.
/// Durum çubuğu hangi işlemin aktif olduğunu gösterir.
/// </summary>
public partial class MainForm : Form
{
    private readonly TextToSpeechService _tts = new();
    private readonly SpeechToTextService _stt = new();

    public MainForm()
    {
        InitializeComponent();

        _tts.StateChanged += OnTtsStateChanged;
        _stt.Recognized += OnRecognized;
        _stt.Hypothesized += OnHypothesized;
        _stt.StatusChanged += OnSttStatus;
        _stt.ErrorOccurred += OnSttError;

        FormClosing += (_, _) =>
        {
            _tts.Dispose();
            _stt.Dispose();
        };

        LoadVoices();
        trackRate.Value = _tts.Rate;

        if (_tts.HasTurkishVoice)
        {
            SetStatus("Hazır");
        }
        else
        {
            SetStatus("Türkçe ses bulunamadı: Ayarlar → Saat ve dil → Konuşma → Ses ekle");
        }
    }

    private void LoadVoices()
    {
        cmbVoice.Items.Clear();
        foreach (string name in _tts.GetVoiceNames())
        {
            cmbVoice.Items.Add(name);
        }
        if (cmbVoice.Items.Count > 0)
        {
            // Servis Türkçe sesi varsayılan olarak seçer; listede de o ses seçili görünür.
            cmbVoice.SelectedIndex = Math.Max(0, _tts.SelectedVoiceIndex);
        }
    }

    // --- Text-to-Speech olayları ---

    private async void btnSpeak_Click(object sender, EventArgs e)
    {
        string text = txtTts.Text.Trim();
        if (text.Length == 0)
        {
            MessageBox.Show(this, "Lütfen seslendirilecek bir metin girin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            btnPause.Text = "Duraklat";
            await _tts.SpeakAsync(text);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Seslendirme başlatılamadı:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnPause_Click(object sender, EventArgs e)
    {
        if (_tts.State == SpeechState.Speaking)
        {
            _tts.Pause();
            btnPause.Text = "Devam Et";
        }
        else if (_tts.State == SpeechState.Paused)
        {
            _tts.Resume();
            btnPause.Text = "Duraklat";
        }
    }

    private void btnStopTts_Click(object sender, EventArgs e)
    {
        _tts.Stop();
        btnPause.Text = "Duraklat";
    }

    private void btnClearTts_Click(object sender, EventArgs e) => txtTts.Clear();

    private void cmbVoice_SelectedIndexChanged(object sender, EventArgs e)
    {
        _tts.SelectVoice(cmbVoice.SelectedIndex);
    }

    private void trackRate_Scroll(object sender, EventArgs e) => _tts.Rate = trackRate.Value;

    private void OnTtsStateChanged(SpeechState state) => Ui(() =>
    {
        switch (state)
        {
            case SpeechState.Speaking:
                SetStatus("Seslendiriliyor (Text-to-Speech)...", active: true);
                break;
            case SpeechState.Paused:
                SetStatus("Seslendirme duraklatıldı", active: true);
                break;
            default:
                btnPause.Text = "Duraklat";
                if (!_stt.IsListening)
                {
                    SetStatus("Hazır");
                }
                break;
        }
    });

    // --- Speech-to-Text olayları ---

    private async void btnListen_Click(object sender, EventArgs e)
    {
        btnListen.Enabled = false;
        SetStatus("Konuşma tanıma hazırlanıyor...", active: true);

        await _stt.StartAsync();
        if (_stt.IsListening)
        {
            btnStopStt.Enabled = true;
            SetStatus("Dinleniyor (Speech-to-Text)... Konuşabilirsiniz.", active: true);
        }
        else
        {
            // Hata olursa OnSttError çağrılır ve kullanıcı bilgilendirilir.
            btnListen.Enabled = true;
        }
    }

    private void btnStopStt_Click(object sender, EventArgs e)
    {
        _stt.Stop();
        btnListen.Enabled = true;
        btnStopStt.Enabled = false;
        if (_tts.State != SpeechState.Speaking)
        {
            SetStatus("Hazır");
        }
    }

    private void btnClearStt_Click(object sender, EventArgs e) => txtStt.Clear();

    private void btnSaveStt_Click(object sender, EventArgs e)
    {
        if (txtStt.TextLength == 0)
        {
            MessageBox.Show(this, "Kaydedilecek metin bulunmuyor.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, txtStt.Text);
            MessageBox.Show(this, "Metin kaydedildi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Dosya kaydedilemedi:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnRecognized(string text) => Ui(() =>
    {
        // Tanınan her ifade zaman damgasıyla eklenir (isteğe bağlı geliştirme).
        txtStt.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
    });

    private void OnHypothesized(string partial) => Ui(() =>
    {
        if (_stt.IsListening)
        {
            SetStatus($"Dinleniyor... \"{partial}\"", active: true);
        }
    });

    private void OnSttStatus(string message) => Ui(() => SetStatus(message, active: true));

    private void OnSttError(string message) => Ui(() =>
    {
        btnListen.Enabled = true;
        btnStopStt.Enabled = false;
        SetStatus("Konuşma tanıma hatası", active: false);
        MessageBox.Show(this,
            "Mikrofona veya konuşma tanıma servisine erişilemedi.\n\n" +
            $"Ayrıntı: {message}\n\n" +
            "Bir mikrofonun bağlı olduğundan ve Windows'un mikrofon izninin " +
            "açık olduğundan emin olun (Ayarlar → Gizlilik → Mikrofon).",
            "Konuşma Tanıma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    });

    // --- Yardımcılar ---

    private void SetStatus(string text, bool active = false)
    {
        lblStatus.Text = text;
        lblStatus.BackColor = active ? Color.FromArgb(21, 101, 192) : Color.FromArgb(69, 90, 100);
        lblStatus.ForeColor = Color.White;
    }

    private void Ui(Action action)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }
        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }
}
