using System;
using System.Drawing;
using System.Windows.Forms;

namespace OkulBilgiSistemi.WinForms
{
    public class LoginForm : Form
    {
        private readonly TextBox userNameTextBox;
        private readonly TextBox passwordTextBox;
        private readonly Label messageLabel;

        public LoginForm()
        {
            Text = "Okul Bilgi Sistemi - Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 235);
            Font = new Font("Segoe UI", 10F);

            var titleLabel = new Label
            {
                Text = "Kullanıcı Girişi",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(28, 22),
                Size = new Size(320, 35)
            };

            var userNameLabel = new Label
            {
                Text = "Kullanıcı Adı",
                Location = new Point(30, 76),
                Size = new Size(110, 25)
            };

            userNameTextBox = new TextBox
            {
                Location = new Point(150, 74),
                Size = new Size(190, 25)
            };

            var passwordLabel = new Label
            {
                Text = "Şifre",
                Location = new Point(30, 112),
                Size = new Size(110, 25)
            };

            passwordTextBox = new TextBox
            {
                Location = new Point(150, 110),
                Size = new Size(190, 25),
                UseSystemPasswordChar = true
            };

            messageLabel = new Label
            {
                Location = new Point(30, 145),
                Size = new Size(310, 24),
                ForeColor = Color.FromArgb(180, 30, 30)
            };

            var loginButton = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(150, 178),
                Size = new Size(92, 30)
            };

            var cancelButton = new Button
            {
                Text = "Vazgeç",
                Location = new Point(248, 178),
                Size = new Size(92, 30),
                DialogResult = DialogResult.Cancel
            };

            loginButton.Click += LoginButton_Click;
            AcceptButton = loginButton;
            CancelButton = cancelButton;

            Controls.Add(titleLabel);
            Controls.Add(userNameLabel);
            Controls.Add(userNameTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(passwordTextBox);
            Controls.Add(messageLabel);
            Controls.Add(loginButton);
            Controls.Add(cancelButton);
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (userNameTextBox.Text.Trim() == "admin" && passwordTextBox.Text == "1234")
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            messageLabel.Text = "Kullanıcı adı veya şifre hatalı.";
            passwordTextBox.Clear();
            passwordTextBox.Focus();
        }
    }
}
