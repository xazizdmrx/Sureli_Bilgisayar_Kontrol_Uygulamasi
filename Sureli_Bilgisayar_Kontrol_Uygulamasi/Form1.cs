namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

public partial class Form1 : Form
{
    private LimitEngine? _engine;
    private NotifyIcon? _trayIcon;
    private ToolStripMenuItem? _miExit;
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
        _miExit = new ToolStripMenuItem("Çıkış");
        _miExit.Click += (_, _) => TryExitWithPassword();
        menu.Items.Add(_miExit);
        var miUninstall = new ToolStripMenuItem("Uygulamayı kaldır (parola gerekir)");
        miUninstall.Click += (_, _) => TryUninstallWithPassword();
        menu.Items.Add(miUninstall);
        _trayIcon.ContextMenuStrip = menu;
        UpdateTrayExitMenuText();
    }

    private void SetupEngine()
    {
        _engine = new LimitEngine();
        _engine.Warning10MinLeft += OnWarning10MinLeft;
        _engine.Warning5MinLeft += OnWarning5MinLeft;
        _engine.Warning2MinLeft += OnWarning2MinLeft;
        _engine.Countdown60SecStarted += OnCountdown60SecStarted;
    }

    /// <summary>Olaylar arka plan thread'inden gelir; UI thread'e alırız.</summary>
    private void OnWarning10MinLeft()
    {
        if (IsDisposed) return;
        BeginInvoke(() =>
        {
            MessageBox.Show("Günlük kullanım sürenizden 10 dakika kaldı.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private void OnWarning5MinLeft()
    {
        if (IsDisposed) return;
        BeginInvoke(() =>
        {
            MessageBox.Show("Günlük kullanım sürenizden 5 dakika kaldı.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private void OnWarning2MinLeft()
    {
        if (IsDisposed) return;
        BeginInvoke(() =>
        {
            MessageBox.Show("Günlük kullanım sürenizden 2 dakika kaldı.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private void OnCountdown60SecStarted()
    {
        if (IsDisposed) return;
        BeginInvoke(() =>
        {
            var countdown = new CountdownForm(_engine!);
            countdown.Show();
        });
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
        lblConfigPath.Text = "Ayarlar ve parola güvenli konumda saklanır.";
        if (AppPassword.IsSet())
            lblAdminWarning.Text = "Ayarları kaydetmek ve kapatmak için uygulama parolası gerekir (büyükler için).";
        else
            lblAdminWarning.Text = "İlk kayıtta uygulama parolası belirlemeniz istenecek.";
        UpdateTrayExitMenuText();
    }

    /// <summary>Tray'deki Çıkış menü metnini parola durumuna göre günceller.</summary>
    private void UpdateTrayExitMenuText()
    {
        if (_miExit != null)
            _miExit.Text = AppPassword.IsSet() ? "Kapat (parola gerekir)" : "Çıkış";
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
        var existing = ConfigManager.Load();
        c.MondayRanges = existing.MondayRanges ?? new List<TimeRangeEntry>();
        c.TuesdayRanges = existing.TuesdayRanges ?? new List<TimeRangeEntry>();
        c.WednesdayRanges = existing.WednesdayRanges ?? new List<TimeRangeEntry>();
        c.ThursdayRanges = existing.ThursdayRanges ?? new List<TimeRangeEntry>();
        c.FridayRanges = existing.FridayRanges ?? new List<TimeRangeEntry>();
        c.SaturdayRanges = existing.SaturdayRanges ?? new List<TimeRangeEntry>();
        c.SundayRanges = existing.SundayRanges ?? new List<TimeRangeEntry>();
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

    private void BtnAllowedHours_Click(object? sender, EventArgs e)
    {
        if (AppPassword.IsSet())
        {
            using var pwd = new PasswordDialog(setMode: false);
            if (pwd.ShowDialog(this) != DialogResult.OK) return;
            if (!AppPassword.Verify(pwd.EnteredPassword))
            {
                MessageBox.Show("Parola hatalı.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        var config = ConfigManager.Load();
        using var dlg = new AllowedHoursDialog(config);
        if (dlg.ShowDialog(this) == DialogResult.OK && ConfigManager.Save(config))
        {
            MessageBox.Show("İzin verilen saatler kaydedildi.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _engine?.ReloadConfigIfNeeded();
        }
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

    /// <summary>Çıkış için uygulama parolası ister (parola varsa); doğru ise uygulamayı kapatır. Parola yoksa doğrudan kapatır (güncelleme / ilk kurulum için).</summary>
    private void TryExitWithPassword()
    {
        if (!AppPassword.IsSet())
        {
            ConfigManager.RequestGracefulShutdown();
            Application.Exit();
            return;
        }
        using var dlg = new PasswordDialog(setMode: false);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        if (!AppPassword.Verify(dlg.EnteredPassword))
        {
            MessageBox.Show("Parola hatalı. Uygulama kapatılamadı.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        ConfigManager.RequestGracefulShutdown();
        Application.Exit();
    }

    /// <summary>Parola ile tüm verileri (config + parola klasörü) siler ve uygulamayı kapatır.</summary>
    private void TryUninstallWithPassword()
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
            if (MessageBox.Show("Parola tanımlı değil. Tüm ayar ve parola verileri silinsin, uygulama kapansın mı?", "Süre Sınırlayıcı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
        }
        ConfigManager.RequestGracefulShutdown();
        if (!ConfigManager.DeleteAllData())
        {
            MessageBox.Show("Veri klasörü silinemedi. Yönetici olarak çalıştırmayı deneyin.", "Süre Sınırlayıcı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Application.Exit();
    }

    private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        if (_engine != null)
        {
            _engine.Warning10MinLeft -= OnWarning10MinLeft;
            _engine.Warning5MinLeft -= OnWarning5MinLeft;
            _engine.Warning2MinLeft -= OnWarning2MinLeft;
            _engine.Countdown60SecStarted -= OnCountdown60SecStarted;
            _engine.Dispose();
        }
        _trayIcon?.Dispose();
        _refreshTimer?.Stop();
    }
}
