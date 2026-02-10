namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Mevcut parola + yeni parola (tekrar) ile parola değiştirme penceresi.
/// </summary>
public sealed class ChangePasswordDialog : Form
{
    private readonly TextBox _txtCurrent;
    private readonly TextBox _txtNew;
    private readonly TextBox _txtConfirm;

    public string CurrentPassword => _txtCurrent.Text ?? "";
    public string NewPassword => _txtNew.Text ?? "";

    public ChangePasswordDialog()
    {
        Text = "Parolayı değiştir";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(360, 220);
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        int y = 12;
        _txtCurrent = AddRow("Mevcut parola:", y, out y);
        _txtNew = AddRow("Yeni parola:", y, out y);
        _txtConfirm = AddRow("Yeni parola (tekrar):", y, out y);

        var btnOk = new Button { Text = "Değiştir", Location = new Point(12, y + 8), Size = new Size(100, 28) };
        var btnCancel = new Button { Text = "İptal", Location = new Point(118, y + 8), Size = new Size(100, 28) };
        btnOk.Click += BtnOk_Click;
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnOk;
        CancelButton = btnCancel;
        Controls.Add(btnOk);
        Controls.Add(btnCancel);
    }

    private TextBox AddRow(string labelText, int y, out int nextY)
    {
        var lbl = new Label { Text = labelText, Location = new Point(12, y), AutoSize = true };
        var txt = new TextBox { Location = new Point(12, y + 22), Size = new Size(320, 23), UseSystemPasswordChar = true };
        Controls.Add(lbl);
        Controls.Add(txt);
        nextY = y + 50;
        return txt;
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_txtCurrent.Text))
        {
            MessageBox.Show("Mevcut parolayı girin.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_txtNew.Text?.Length < 4 == true)
        {
            MessageBox.Show("Yeni parola en az 4 karakter olmalı.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_txtNew.Text != _txtConfirm.Text)
        {
            MessageBox.Show("Yeni parolalar eşleşmiyor.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}
