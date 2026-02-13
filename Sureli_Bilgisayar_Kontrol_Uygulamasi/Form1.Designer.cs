namespace Sureli_Bilgisayar_Kontrol_Uygulamasi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpAyarlar = new GroupBox();
            lblAdminWarning = new Label();
            lblConfigPath = new Label();
            numIdleSec = new NumericUpDown();
            label5 = new Label();
            numResetHour = new NumericUpDown();
            label4 = new Label();
            txtTargetUser = new TextBox();
            label3 = new Label();
            comboAction = new ComboBox();
            label2 = new Label();
            numDailyMinutes = new NumericUpDown();
            label1 = new Label();
            btnSave = new Button();
            btnStartup = new Button();
            btnChangePassword = new Button();
            btnAllowedHours = new Button();
            progressBar = new ProgressBar();
            lblUsed = new Label();
            lblLimit = new Label();
            grpAyarlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numIdleSec).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numResetHour).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDailyMinutes).BeginInit();
            SuspendLayout();
            //
            // grpAyarlar
            //
            grpAyarlar.Controls.Add(lblAdminWarning);
            grpAyarlar.Controls.Add(lblConfigPath);
            grpAyarlar.Controls.Add(numIdleSec);
            grpAyarlar.Controls.Add(label5);
            grpAyarlar.Controls.Add(numResetHour);
            grpAyarlar.Controls.Add(label4);
            grpAyarlar.Controls.Add(txtTargetUser);
            grpAyarlar.Controls.Add(label3);
            grpAyarlar.Controls.Add(comboAction);
            grpAyarlar.Controls.Add(label2);
            grpAyarlar.Controls.Add(numDailyMinutes);
            grpAyarlar.Controls.Add(label1);
            grpAyarlar.Location = new Point(12, 12);
            grpAyarlar.Name = "grpAyarlar";
            grpAyarlar.Size = new Size(420, 220);
            grpAyarlar.TabIndex = 0;
            grpAyarlar.TabStop = false;
            grpAyarlar.Text = "Ayarlar (parola ile korumalı)";
            //
            // lblAdminWarning
            //
            lblAdminWarning.ForeColor = Color.DarkOrange;
            lblAdminWarning.Location = new Point(12, 185);
            lblAdminWarning.Name = "lblAdminWarning";
            lblAdminWarning.Size = new Size(400, 30);
            lblAdminWarning.TabIndex = 11;
            lblAdminWarning.Text = "";
            //
            // lblConfigPath
            //
            lblConfigPath.AutoSize = true;
            lblConfigPath.Font = new Font("Segoe UI", 7F);
            lblConfigPath.Location = new Point(12, 158);
            lblConfigPath.Name = "lblConfigPath";
            lblConfigPath.Size = new Size(200, 12);
            lblConfigPath.TabIndex = 10;
            lblConfigPath.Text = "Config: ";
            //
            // label5
            //
            label5.AutoSize = true;
            label5.Location = new Point(12, 128);
            label5.Name = "label5";
            label5.Size = new Size(140, 15);
            label5.TabIndex = 8;
            label5.Text = "Idle eşiği (saniye):";
            //
            // numIdleSec
            //
            numIdleSec.Location = new Point(200, 126);
            numIdleSec.Maximum = 600;
            numIdleSec.Minimum = 10;
            numIdleSec.Value = 60;
            numIdleSec.Name = "numIdleSec";
            numIdleSec.Size = new Size(100, 23);
            numIdleSec.TabIndex = 9;
            //
            // label4
            //
            label4.AutoSize = true;
            label4.Location = new Point(12, 98);
            label4.Name = "label4";
            label4.Size = new Size(180, 15);
            label4.TabIndex = 6;
            label4.Text = "Günlük sıfırlama saati (UTC):";
            //
            // numResetHour
            //
            numResetHour.Location = new Point(200, 96);
            numResetHour.Maximum = 23;
            numResetHour.Name = "numResetHour";
            numResetHour.Size = new Size(100, 23);
            numResetHour.TabIndex = 7;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Location = new Point(12, 68);
            label3.Name = "label3";
            label3.Size = new Size(170, 15);
            label3.TabIndex = 4;
            label3.Text = "Hedef kullanıcı (boş=hepsi):";
            //
            // txtTargetUser
            //
            txtTargetUser.Location = new Point(200, 66);
            txtTargetUser.Name = "txtTargetUser";
            txtTargetUser.Size = new Size(200, 23);
            txtTargetUser.TabIndex = 5;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(12, 42);
            label2.Name = "label2";
            label2.Size = new Size(120, 15);
            label2.TabIndex = 2;
            label2.Text = "Limit aşılınca:";
            //
            // comboAction
            //
            comboAction.DropDownStyle = ComboBoxStyle.DropDownList;
            comboAction.FormattingEnabled = true;
            comboAction.Items.AddRange(new object[] { "Oturumu kilitle", "Oturumu kapat" });
            comboAction.Location = new Point(200, 39);
            comboAction.Name = "comboAction";
            comboAction.Size = new Size(200, 23);
            comboAction.TabIndex = 3;
            comboAction.SelectedIndex = 0;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(160, 15);
            label1.TabIndex = 0;
            label1.Text = "Günlük limit (dakika):";
            //
            // numDailyMinutes
            //
            numDailyMinutes.Location = new Point(200, 16);
            numDailyMinutes.Maximum = 1440;
            numDailyMinutes.Minimum = 1;
            numDailyMinutes.Value = 120;
            numDailyMinutes.Name = "numDailyMinutes";
            numDailyMinutes.Size = new Size(100, 23);
            numDailyMinutes.TabIndex = 1;
            //
            // btnSave
            //
            btnSave.Location = new Point(12, 238);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 28);
            btnSave.TabIndex = 1;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            //
            // btnStartup
            //
            btnStartup.Location = new Point(138, 238);
            btnStartup.Name = "btnStartup";
            btnStartup.Size = new Size(180, 28);
            btnStartup.TabIndex = 2;
            btnStartup.Text = "Windows ile başlat";
            btnStartup.UseVisualStyleBackColor = true;
            btnStartup.Click += BtnStartup_Click;
            //
            // btnChangePassword
            //
            btnChangePassword.Location = new Point(324, 238);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(108, 28);
            btnChangePassword.TabIndex = 6;
            btnChangePassword.Text = "Parolayı değiştir";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += BtnChangePassword_Click;
            //
            // btnAllowedHours
            //
            btnAllowedHours.Location = new Point(12, 272);
            btnAllowedHours.Name = "btnAllowedHours";
            btnAllowedHours.Size = new Size(140, 28);
            btnAllowedHours.TabIndex = 7;
            btnAllowedHours.Text = "İzin verilen saatler";
            btnAllowedHours.UseVisualStyleBackColor = true;
            btnAllowedHours.Click += BtnAllowedHours_Click;
            //
            // progressBar
            //
            progressBar.Location = new Point(12, 306);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(420, 22);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.TabIndex = 3;
            //
            // lblUsed
            //
            lblUsed.AutoSize = true;
            lblUsed.Location = new Point(12, 334);
            lblUsed.Name = "lblUsed";
            lblUsed.Size = new Size(100, 15);
            lblUsed.TabIndex = 4;
            lblUsed.Text = "Kullanılan: 0 dk";
            //
            // lblLimit
            //
            lblLimit.AutoSize = true;
            lblLimit.Location = new Point(12, 352);
            lblLimit.Name = "lblLimit";
            lblLimit.Size = new Size(80, 15);
            lblLimit.TabIndex = 5;
            lblLimit.Text = "Limit: 0 dk";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 378);
            Controls.Add(lblLimit);
            Controls.Add(lblUsed);
            Controls.Add(progressBar);
            Controls.Add(btnAllowedHours);
            Controls.Add(btnChangePassword);
            Controls.Add(btnStartup);
            Controls.Add(btnSave);
            Controls.Add(grpAyarlar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Süre Sınırlayıcı - Ebeveyn Kontrolü";
            FormClosed += Form1_FormClosed;
            grpAyarlar.ResumeLayout(false);
            grpAyarlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numIdleSec).EndInit();
            ((System.ComponentModel.ISupportInitialize)numResetHour).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDailyMinutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpAyarlar;
        private Label label1;
        private NumericUpDown numDailyMinutes;
        private Label label2;
        private ComboBox comboAction;
        private Label label3;
        private TextBox txtTargetUser;
        private Label label4;
        private NumericUpDown numResetHour;
        private Label label5;
        private NumericUpDown numIdleSec;
        private Label lblConfigPath;
        private Label lblAdminWarning;
        private Button btnSave;
        private Button btnStartup;
        private Button btnChangePassword;
        private Button btnAllowedHours;
        private ProgressBar progressBar;
        private Label lblUsed;
        private Label lblLimit;
    }
}
