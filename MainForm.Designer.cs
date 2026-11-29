namespace YMH219_SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblStatus;

    private System.Windows.Forms.GroupBox grpTts;
    private System.Windows.Forms.RichTextBox txtTts;
    private System.Windows.Forms.Button btnSpeak;
    private System.Windows.Forms.Button btnPause;
    private System.Windows.Forms.Button btnStopTts;
    private System.Windows.Forms.Button btnClearTts;
    private System.Windows.Forms.Label lblVoice;
    private System.Windows.Forms.ComboBox cmbVoice;
    private System.Windows.Forms.Label lblRate;
    private System.Windows.Forms.TrackBar trackRate;

    private System.Windows.Forms.GroupBox grpStt;
    private System.Windows.Forms.RichTextBox txtStt;
    private System.Windows.Forms.Button btnListen;
    private System.Windows.Forms.Button btnStopStt;
    private System.Windows.Forms.Button btnClearStt;
    private System.Windows.Forms.Button btnSaveStt;
    private System.Windows.Forms.Label lblSttHint;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblStatus = new System.Windows.Forms.Label();
        this.grpTts = new System.Windows.Forms.GroupBox();
        this.txtTts = new System.Windows.Forms.RichTextBox();
        this.btnSpeak = new System.Windows.Forms.Button();
        this.btnPause = new System.Windows.Forms.Button();
        this.btnStopTts = new System.Windows.Forms.Button();
        this.btnClearTts = new System.Windows.Forms.Button();
        this.lblVoice = new System.Windows.Forms.Label();
        this.cmbVoice = new System.Windows.Forms.ComboBox();
        this.lblRate = new System.Windows.Forms.Label();
        this.trackRate = new System.Windows.Forms.TrackBar();
        this.grpStt = new System.Windows.Forms.GroupBox();
        this.txtStt = new System.Windows.Forms.RichTextBox();
        this.btnListen = new System.Windows.Forms.Button();
        this.btnStopStt = new System.Windows.Forms.Button();
        this.btnClearStt = new System.Windows.Forms.Button();
        this.btnSaveStt = new System.Windows.Forms.Button();
        this.lblSttHint = new System.Windows.Forms.Label();
        this.grpTts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.trackRate)).BeginInit();
        this.grpStt.SuspendLayout();
        this.SuspendLayout();
        //
        // lblStatus
        //
        this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblStatus.Location = new System.Drawing.Point(12, 10);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(696, 26);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "Hazır";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // grpTts
        //
        this.grpTts.Controls.Add(this.txtTts);
        this.grpTts.Controls.Add(this.btnSpeak);
        this.grpTts.Controls.Add(this.btnPause);
        this.grpTts.Controls.Add(this.btnStopTts);
        this.grpTts.Controls.Add(this.btnClearTts);
        this.grpTts.Controls.Add(this.lblVoice);
        this.grpTts.Controls.Add(this.cmbVoice);
        this.grpTts.Controls.Add(this.lblRate);
        this.grpTts.Controls.Add(this.trackRate);
        this.grpTts.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.grpTts.Location = new System.Drawing.Point(12, 42);
        this.grpTts.Name = "grpTts";
        this.grpTts.Size = new System.Drawing.Size(696, 230);
        this.grpTts.TabIndex = 1;
        this.grpTts.TabStop = false;
        this.grpTts.Text = "Metin → Konuşma (Text-to-Speech)";
        //
        // txtTts
        //
        this.txtTts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtTts.Location = new System.Drawing.Point(16, 26);
        this.txtTts.Name = "txtTts";
        this.txtTts.Size = new System.Drawing.Size(496, 150);
        this.txtTts.TabIndex = 0;
        this.txtTts.Text = "Merhaba, bu bir metin seslendirme denemesidir.";
        //
        // btnSpeak
        //
        this.btnSpeak.Location = new System.Drawing.Point(524, 26);
        this.btnSpeak.Name = "btnSpeak";
        this.btnSpeak.Size = new System.Drawing.Size(156, 30);
        this.btnSpeak.TabIndex = 1;
        this.btnSpeak.Text = "Seslendir (Başlat)";
        this.btnSpeak.UseVisualStyleBackColor = true;
        this.btnSpeak.Click += new System.EventHandler(this.btnSpeak_Click);
        //
        // btnPause
        //
        this.btnPause.Location = new System.Drawing.Point(524, 62);
        this.btnPause.Name = "btnPause";
        this.btnPause.Size = new System.Drawing.Size(156, 30);
        this.btnPause.TabIndex = 2;
        this.btnPause.Text = "Duraklat";
        this.btnPause.UseVisualStyleBackColor = true;
        this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
        //
        // btnStopTts
        //
        this.btnStopTts.Location = new System.Drawing.Point(524, 98);
        this.btnStopTts.Name = "btnStopTts";
        this.btnStopTts.Size = new System.Drawing.Size(156, 30);
        this.btnStopTts.TabIndex = 3;
        this.btnStopTts.Text = "Durdur";
        this.btnStopTts.UseVisualStyleBackColor = true;
        this.btnStopTts.Click += new System.EventHandler(this.btnStopTts_Click);
        //
        // btnClearTts
        //
        this.btnClearTts.Location = new System.Drawing.Point(524, 134);
        this.btnClearTts.Name = "btnClearTts";
        this.btnClearTts.Size = new System.Drawing.Size(156, 30);
        this.btnClearTts.TabIndex = 4;
        this.btnClearTts.Text = "Temizle";
        this.btnClearTts.UseVisualStyleBackColor = true;
        this.btnClearTts.Click += new System.EventHandler(this.btnClearTts_Click);
        //
        // lblVoice
        //
        this.lblVoice.AutoSize = true;
        this.lblVoice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
        this.lblVoice.Location = new System.Drawing.Point(16, 190);
        this.lblVoice.Name = "lblVoice";
        this.lblVoice.Size = new System.Drawing.Size(30, 15);
        this.lblVoice.TabIndex = 5;
        this.lblVoice.Text = "Ses:";
        //
        // cmbVoice
        //
        this.cmbVoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbVoice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
        this.cmbVoice.Location = new System.Drawing.Point(58, 186);
        this.cmbVoice.Name = "cmbVoice";
        this.cmbVoice.Size = new System.Drawing.Size(250, 23);
        this.cmbVoice.TabIndex = 6;
        this.cmbVoice.SelectedIndexChanged += new System.EventHandler(this.cmbVoice_SelectedIndexChanged);
        //
        // lblRate
        //
        this.lblRate.AutoSize = true;
        this.lblRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
        this.lblRate.Location = new System.Drawing.Point(330, 190);
        this.lblRate.Name = "lblRate";
        this.lblRate.Size = new System.Drawing.Size(30, 15);
        this.lblRate.TabIndex = 7;
        this.lblRate.Text = "Hız:";
        //
        // trackRate
        //
        this.trackRate.Location = new System.Drawing.Point(366, 182);
        this.trackRate.Maximum = 10;
        this.trackRate.Minimum = -10;
        this.trackRate.Name = "trackRate";
        this.trackRate.Size = new System.Drawing.Size(150, 45);
        this.trackRate.TabIndex = 8;
        this.trackRate.TickFrequency = 2;
        this.trackRate.Value = 0;
        this.trackRate.Scroll += new System.EventHandler(this.trackRate_Scroll);
        //
        // grpStt
        //
        this.grpStt.Controls.Add(this.txtStt);
        this.grpStt.Controls.Add(this.btnListen);
        this.grpStt.Controls.Add(this.btnStopStt);
        this.grpStt.Controls.Add(this.btnClearStt);
        this.grpStt.Controls.Add(this.btnSaveStt);
        this.grpStt.Controls.Add(this.lblSttHint);
        this.grpStt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.grpStt.Location = new System.Drawing.Point(12, 282);
        this.grpStt.Name = "grpStt";
        this.grpStt.Size = new System.Drawing.Size(696, 222);
        this.grpStt.TabIndex = 2;
        this.grpStt.TabStop = false;
        this.grpStt.Text = "Konuşma → Metin (Speech-to-Text)";
        //
        // txtStt
        //
        this.txtStt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
        this.txtStt.Location = new System.Drawing.Point(16, 26);
        this.txtStt.Name = "txtStt";
        this.txtStt.ReadOnly = true;
        this.txtStt.Size = new System.Drawing.Size(496, 150);
        this.txtStt.TabIndex = 0;
        this.txtStt.TabStop = false;
        this.txtStt.Text = "";
        //
        // btnListen
        //
        this.btnListen.Location = new System.Drawing.Point(524, 26);
        this.btnListen.Name = "btnListen";
        this.btnListen.Size = new System.Drawing.Size(156, 30);
        this.btnListen.TabIndex = 1;
        this.btnListen.Text = "Dinle (Başlat)";
        this.btnListen.UseVisualStyleBackColor = true;
        this.btnListen.Click += new System.EventHandler(this.btnListen_Click);
        //
        // btnStopStt
        //
        this.btnStopStt.Enabled = false;
        this.btnStopStt.Location = new System.Drawing.Point(524, 62);
        this.btnStopStt.Name = "btnStopStt";
        this.btnStopStt.Size = new System.Drawing.Size(156, 30);
        this.btnStopStt.TabIndex = 2;
        this.btnStopStt.Text = "Durdur";
        this.btnStopStt.UseVisualStyleBackColor = true;
        this.btnStopStt.Click += new System.EventHandler(this.btnStopStt_Click);
        //
        // btnClearStt
        //
        this.btnClearStt.Location = new System.Drawing.Point(524, 98);
        this.btnClearStt.Name = "btnClearStt";
        this.btnClearStt.Size = new System.Drawing.Size(156, 30);
        this.btnClearStt.TabIndex = 3;
        this.btnClearStt.Text = "Temizle";
        this.btnClearStt.UseVisualStyleBackColor = true;
        this.btnClearStt.Click += new System.EventHandler(this.btnClearStt_Click);
        //
        // btnSaveStt
        //
        this.btnSaveStt.Location = new System.Drawing.Point(524, 134);
        this.btnSaveStt.Name = "btnSaveStt";
        this.btnSaveStt.Size = new System.Drawing.Size(156, 30);
        this.btnSaveStt.TabIndex = 4;
        this.btnSaveStt.Text = ".txt Kaydet";
        this.btnSaveStt.UseVisualStyleBackColor = true;
        this.btnSaveStt.Click += new System.EventHandler(this.btnSaveStt_Click);
        //
        // lblSttHint
        //
        this.lblSttHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
        this.lblSttHint.ForeColor = System.Drawing.Color.DimGray;
        this.lblSttHint.Location = new System.Drawing.Point(16, 182);
        this.lblSttHint.Name = "lblSttHint";
        this.lblSttHint.Size = new System.Drawing.Size(496, 30);
        this.lblSttHint.TabIndex = 5;
        this.lblSttHint.Text = "Not: Türkçe konuşma tanıma çevrimdışı çalışır; dil modeli ilk kullanımda bir kez indirilir (~35 MB).";
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(720, 514);
        this.Controls.Add(this.grpStt);
        this.Controls.Add(this.grpTts);
        this.Controls.Add(this.lblStatus);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · Speech-to-Text / Text-to-Speech";
        this.grpTts.ResumeLayout(false);
        this.grpTts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.trackRate)).EndInit();
        this.grpStt.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
