namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

public partial class Form1 : Form
{
    private LimitEngine? _engine;
    private NotifyIcon? _trayIcon;
    private System.Windows.Forms.Timer? _refreshTimer;

    public Form1()
    {
        InitializeComponent();
        SetupTray();
        SetupEngine();
        LoadConfigToForm();
        RefreshUi();
        StartRefreshTimer();
    }

    private void SetupTray()
    {
        _trayIcon = new NotifyIcon
        {
            Text = "Süre Sınırlayıcı",
            Icon = SystemIcons.Shield,
            Visible = true
        };
        _trayIcon.DoubleClick += (_, _) => { Show(); WindowState = FormWindowState.Normal; BringToFront(); };
        var menu = new ContextMenuStrip();
        var miOpen = new ToolStripMenuItem("Ayarları Aç");
        miOpen.Click += (_, _) => { Show(); WindowState = FormWindowState.Normal; BringToFront(); };
        menu.Items.Add(miOpen);
        menu.Items.Add(new ToolStripSeparator());
        var miExit = new ToolStripMenuItem("Çıkış");
        miExit.Click += (_, _) => Application.Exit();
        menu.Items.Add(miExit);
        _trayIcon.ContextMenuStrip = menu;
    }

    private void SetupEngine()
    {
        _engine = new LimitEngine();
    }

    private void StartRefreshTimer()
    {
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 5000 };
        _refreshTimer.Tick += (_, _) => RefreshUi();
        _refreshTimer.Start();
    }

    private void LoadConfigToForm()
    {
        var c = ConfigManager.Load();
        numDailyMinutes.Value = Math.Clamp(c.DailyLimitMinutes, 1, 24 * 60);
        comboAction.SelectedIndex = (c.ActionOnLimit ?? "Lock").Trim().Equals("LogOff", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        txtTargetUser.Text = c.TargetUserName ?? "";
        numResetHour.Value = Math.Clamp(c.ResetHourUtc, 0, 23);
        numIdleSec.Value = Math.Clamp(c.IdleThresholdSeconds, 10, 600);
        lblConfigPath.Text = "Config: " + ConfigManager.ConfigPath;
        if (AppPassword.IsSet())
            lblAdminWarning.Text = "Ayarları kaydetmek için uygulama parolası gerekir.";
        else
            lblAdminWarning.Text = "İlk kayıtta uygulama parolası belirlemeniz istenecek.";
    }

    private void RefreshUi()
    {
        if (_engine == null) return;
        _engine.ReloadConfigIfNeeded();
        double used = _engine.UsedSeconds;
        int limitMin = _engine.Config.DailyLimitMinutes;
        int limitSec = limitMin * 60;
        int usedMin = (int)(used / 60);
        lblUsed.Text = $"Kullanılan: {usedMin} dk";
        lblLimit.Text = $"Limit: {limitMin} dk";
        progressBar.Maximum = limitSec;
        progressBar.Value = Math.Min((int)used, limitSec);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }
        base.OnFormClosing(e);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        // İlk açılışta tray'e minimize edebilirsiniz; şimdilik pencere gösteriyoruz.
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (AppPassword.IsSet())
        {
            using var dlg = new PasswordDialog(setMode: false);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (!AppPassword.Verify(dlg.EnteredPassword))
            {
                MessageBox.Show("Parola hatalı.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        else
        {
            using var dlg = new PasswordDialog(setMode: true);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (!AppPassword.Set(dlg.EnteredPassword))
            {
                MessageBox.Show("Parola kaydedilemedi. Klasör yazma izni olabilir (ilk kurulumda yönetici gerekebilir).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        var c = new AppConfig
        {
            DailyLimitMinutes = (int)numDailyMinutes.Value,
            ActionOnLimit = comboAction.SelectedIndex == 1 ? "LogOff" : "Lock",
            TargetUserName = string.IsNullOrWhiteSpace(txtTargetUser.Text) ? null : txtTargetUser.Text.Trim(),
            ResetHourUtc = (int)numResetHour.Value,
            IdleThresholdSeconds = (int)numIdleSec.Value,
            LogDirectory = null
        };
        if (ConfigManager.Save(c))
        {
            MessageBox.Show("Ayarlar kaydedildi.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _engine?.ReloadConfigIfNeeded();
            LoadConfigToForm();
        }
        else
            MessageBox.Show("Config dosyası yazılamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void BtnChangePassword_Click(object? sender, EventArgs e)
    {
        if (!AppPassword.IsSet())
        {
            MessageBox.Show("Henüz parola belirlenmemiş. Önce ayarları kaydederek parola oluşturun.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dlg = new ChangePasswordDialog();
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        if (!AppPassword.Verify(dlg.CurrentPassword))
        {
            MessageBox.Show("Mevcut parola hatalı.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (AppPassword.Change(dlg.CurrentPassword, dlg.NewPassword))
            MessageBox.Show("Parola değiştirildi.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            MessageBox.Show("Parola güncellenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void BtnStartup_Click(object? sender, EventArgs e)
    {
        try
        {
            const string keyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
            const string valueName = "SureliBilgisayarKontrol";
            using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(keyPath);
            if (key == null) return;
            var exe = Application.ExecutablePath;
            key.SetValue(valueName, "\"" + exe + "\"");
            MessageBox.Show("Windows ile birlikte başlatma kaydedildi.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt defteri yazılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _engine?.Dispose();
        _trayIcon?.Dispose();
        _refreshTimer?.Stop();
    }
}
