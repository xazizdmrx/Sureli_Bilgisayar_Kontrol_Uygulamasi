namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Uygulama parolası girişi veya ilk kurulumda parola belirleme penceresi.
/// </summary>
public sealed class PasswordDialog : Form
{
    private readonly bool _isSetMode;
    private readonly TextBox _txtPassword;
    private readonly TextBox _txtConfirm;
    private readonly Button _btnOk;
    private readonly Button _btnCancel;

    /// <summary>Girilen parola (DialogResult.OK ise anlamlı).</summary>
    public string EnteredPassword { get; private set; } = "";

    /// <param name="setMode">true = ilk kurulum (parola + tekrar), false = sadece parola girişi.</param>
    public PasswordDialog(bool setMode)
    {
        _isSetMode = setMode;
        Text = setMode ? "Uygulama parolası belirle" : "Uygulama parolası";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(360, setMode ? 200 : 160);
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        int y = 16;
        var lbl = new Label
        {
            Text = setMode ? "Yeni parola:" : "Parola:",
            Location = new Point(12, y),
            AutoSize = true
        };
        Controls.Add(lbl);

        _txtPassword = new TextBox
        {
            Location = new Point(12, y + 22),
            Size = new Size(320, 23),
            UseSystemPasswordChar = true
        };
        Controls.Add(_txtPassword);

        y += 50;
        _txtConfirm = new TextBox
        {
            Location = new Point(12, y + 22),
            Size = new Size(320, 23),
            UseSystemPasswordChar = true,
            Visible = setMode
        };
        if (setMode)
        {
            var lblConfirm = new Label { Text = "Parola (tekrar):", Location = new Point(12, y), AutoSize = true };
            Controls.Add(lblConfirm);
            Controls.Add(_txtConfirm);
            y += 50;
        }
        else
            y += 10;

        _btnOk = new Button
        {
            Text = "Tamam",
            Location = new Point(12, y + 8),
            Size = new Size(100, 28)
        };
        _btnCancel = new Button
        {
            Text = "İptal",
            Location = new Point(118, y + 8),
            Size = new Size(100, 28)
        };
        _btnOk.Click += BtnOk_Click;
        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = _btnOk;
        CancelButton = _btnCancel;
        Controls.Add(_btnOk);
        Controls.Add(_btnCancel);
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        string pwd = _txtPassword.Text ?? "";
        if (string.IsNullOrEmpty(pwd))
        {
            MessageBox.Show("Parola boş olamaz.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_isSetMode)
        {
            string confirm = _txtConfirm.Text ?? "";
            if (pwd != confirm)
            {
                MessageBox.Show("Parolalar eşleşmiyor.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pwd.Length < 4)
            {
                MessageBox.Show("En az 4 karakter girin.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        EnteredPassword = pwd;
        DialogResult = DialogResult.OK;
        Close();
    }
}
