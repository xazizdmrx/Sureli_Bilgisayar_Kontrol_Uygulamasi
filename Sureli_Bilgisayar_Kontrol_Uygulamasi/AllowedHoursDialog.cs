namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Her gün için en fazla 5 izin verilen saat aralığı girişi (Pazartesi–Pazar).
/// Config nesnesi referans ile güncellenir; OK'te config'e yazılır.
/// </summary>
public sealed class AllowedHoursDialog : Form
{
    private readonly AppConfig _config;
    private readonly TabControl _tabs;
    private readonly List<TextBox> _startBoxes = new();
    private readonly List<TextBox> _endBoxes = new();

    private static readonly string[] DayNames = { "Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi" };

    public AllowedHoursDialog(AppConfig config)
    {
        _config = config;
        Text = "İzin verilen saatler";
        Size = new Size(420, 380);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;

        _tabs = new TabControl { Dock = DockStyle.Fill };
        for (int day = 0; day < 7; day++)
        {
            var page = new TabPage(DayNames[day]);
            var ranges = GetRangesForDay(day);
            int y = 8;
            for (int slot = 0; slot < 5; slot++)
            {
                var lbl = new Label { Text = $"Aralık {slot + 1}:", Location = new Point(8, y), AutoSize = true };
                var txtStart = new TextBox { Location = new Point(100, y - 2), Size = new Size(70, 23), PlaceholderText = "09:00" };
                var txtEnd = new TextBox { Location = new Point(180, y - 2), Size = new Size(70, 23), PlaceholderText = "17:00" };
                if (slot < ranges.Count)
                {
                    txtStart.Text = ranges[slot].Start;
                    txtEnd.Text = ranges[slot].End;
                }
                page.Controls.Add(lbl);
                page.Controls.Add(txtStart);
                page.Controls.Add(txtEnd);
                _startBoxes.Add(txtStart);
                _endBoxes.Add(txtEnd);
                y += 32;
            }
            _tabs.TabPages.Add(page);
        }

        var btnOk = new Button { Text = "Tamam", Location = new Point(180, 310), Size = new Size(90, 28) };
        var btnCancel = new Button { Text = "İptal", Location = new Point(276, 310), Size = new Size(90, 28) };
        btnOk.Click += BtnOk_Click;
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnOk;
        CancelButton = btnCancel;

        Controls.Add(_tabs);
        Controls.Add(btnOk);
        Controls.Add(btnCancel);
    }

    private List<TimeRangeEntry> GetRangesForDay(int dayIndex)
    {
        var list = dayIndex switch
        {
            0 => _config.SundayRanges,
            1 => _config.MondayRanges,
            2 => _config.TuesdayRanges,
            3 => _config.WednesdayRanges,
            4 => _config.ThursdayRanges,
            5 => _config.FridayRanges,
            6 => _config.SaturdayRanges,
            _ => _config.SundayRanges
        };
        return list ?? new List<TimeRangeEntry>();
    }

    private void SetRangesForDay(int dayIndex, List<TimeRangeEntry> ranges)
    {
        var list = dayIndex switch
        {
            0 => _config.SundayRanges ??= new List<TimeRangeEntry>(),
            1 => _config.MondayRanges ??= new List<TimeRangeEntry>(),
            2 => _config.TuesdayRanges ??= new List<TimeRangeEntry>(),
            3 => _config.WednesdayRanges ??= new List<TimeRangeEntry>(),
            4 => _config.ThursdayRanges ??= new List<TimeRangeEntry>(),
            5 => _config.FridayRanges ??= new List<TimeRangeEntry>(),
            6 => _config.SaturdayRanges ??= new List<TimeRangeEntry>(),
            _ => _config.SundayRanges ??= new List<TimeRangeEntry>()
        };
        list.Clear();
        foreach (var r in ranges)
            list.Add(r);
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        for (int day = 0; day < 7; day++)
        {
            var ranges = new List<TimeRangeEntry>();
            for (int slot = 0; slot < 5; slot++)
            {
                int idx = day * 5 + slot;
                string start = _startBoxes[idx].Text?.Trim() ?? "";
                string end = _endBoxes[idx].Text?.Trim() ?? "";
                if (string.IsNullOrEmpty(start) && string.IsNullOrEmpty(end)) continue;
                if (!TimeRangeEntry.TryParse(start, out _) || !TimeRangeEntry.TryParse(end, out _))
                {
                    MessageBox.Show($"{DayNames[day]} - Aralık {slot + 1}: Geçerli saat girin (örn. 09:00).", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ranges.Add(new TimeRangeEntry { Start = start, End = end });
            }
            SetRangesForDay(day, ranges);
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}
