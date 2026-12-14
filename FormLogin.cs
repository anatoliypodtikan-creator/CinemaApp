using System;
using System.Drawing;
using System.Windows.Forms;
using CinemaApp.Models;

namespace CinemaApp.Forms
{
    public class FormLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnCancel;
        private Label lblHint;

        public User CurrentUser { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Вход в систему";
            this.Size = new Size(440, 340);
            this.MinimumSize = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(40, 20),
                AutoSize = true
            };

            var lblUsername = new Label
            {
                Text = "Логин:",
                Location = new Point(50, 75),
                AutoSize = true
            };
            txtUsername = new TextBox
            {
                Location = new Point(150, 72),
                Size = new Size(220, 25)
            };

            var lblPassword = new Label
            {
                Text = "Пароль:",
                Location = new Point(50, 115),
                AutoSize = true
            };
            txtPassword = new TextBox
            {
                Location = new Point(150, 112),
                Size = new Size(220, 25),
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(60, 170),
                Size = new Size(100, 35)
            };
            btnLogin.Click += BtnLogin_Click;

            btnRegister = new Button
            {
                Text = "Регистрация",
                Location = new Point(165, 170),
                Size = new Size(105, 35)
            };
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(275, 170),
                Size = new Size(100, 35),
                DialogResult = DialogResult.Cancel
            };
            this.CancelButton = btnCancel;

            lblHint = new Label
            {
                Text = "Администратор: admin / 12345678",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            this.Load += (s, e) =>
            {
                lblHint.Location = new Point(
                    this.ClientSize.Width - lblHint.Width - 10,
                    this.ClientSize.Height - lblHint.Height - 8);
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
            this.Controls.Add(btnCancel);
            this.Controls.Add(lblHint);

            // Удобство: Enter подтверждает вход  
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DataStore.Authenticate(login, password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Роль берётся из самой учётной записи  
            CurrentUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var regForm = new FormRegister();
            if (regForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Регистрация прошла успешно. Теперь войдите.",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
