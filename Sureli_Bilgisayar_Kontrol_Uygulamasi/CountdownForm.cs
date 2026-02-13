namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Son 60 saniyede küçük ekranda geriye sayar. Saniyede bir güncellenir (motorun 10 sn örneklemesine bağlı kalmaz).
/// </summary>
public sealed class CountdownForm : Form
{
    private readonly LimitEngine _engine;
    private readonly System.Windows.Forms.Timer _timer;
    private readonly Label _lblCountdown;
    private readonly double _initialRemainingSeconds;
    private readonly DateTime _startTime;

    public CountdownForm(LimitEngine engine)
    {
        _engine = engine;
        _initialRemainingSeconds = Math.Max(0, engine.RemainingSeconds);
        _startTime = DateTime.UtcNow;
        Text = "";
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        Size = new Size(100, 44);
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        ShowInTaskbar = false;
        ControlBox = false;
        MinimizeBox = false;
        MaximizeBox = false;
        BackColor = Color.FromArgb(30, 30, 30);
        Opacity = 0.92;

        var screen = Screen.PrimaryScreen?.WorkingArea ?? Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 800, 600);
        Location = new Point(screen.Right - Width - 12, screen.Bottom - Height - 12);

        _lblCountdown = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent
        };
        Controls.Add(_lblCountdown);

        _timer = new System.Windows.Forms.Timer { Interval = 1000 };
        _timer.Tick += OnTick;
        _timer.Start();
        UpdateLabel();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (_engine.LimitAlreadyEnforced)
        {
            _timer.Stop();
            Close();
            return;
        }
        double elapsed = (DateTime.UtcNow - _startTime).TotalSeconds;
        double remaining = _initialRemainingSeconds - elapsed;
        if (remaining <= 0)
        {
            _timer.Stop();
            Close();
            return;
        }
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        double elapsed = (DateTime.UtcNow - _startTime).TotalSeconds;
        double remaining = _initialRemainingSeconds - elapsed;
        int sec = Math.Max(0, (int)Math.Ceiling(remaining));
        _lblCountdown.Text = $"{sec / 60}:{sec % 60:D2}";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        base.OnFormClosing(e);
    }
}
