using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaApp.Models;

namespace CinemaApp.Forms
{
    public class FormRegister : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtFullName;
        private Button btnCreateAccount;
        private Button btnCancel;

        public FormRegister()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Регистрация";
            this.Size = new Size(440, 340);
            this.MinimumSize = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label
            {
                Text = "Регистрация клиента",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(40, 15),
                AutoSize = true
            };

            var lblUsername = new Label { Text = "Логин:", Location = new Point(40, 65), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(160, 62), Size = new Size(220, 25) };

            var lblPassword = new Label { Text = "Пароль:", Location = new Point(40, 105), AutoSize = true };
            txtPassword = new TextBox
            {
                Location = new Point(160, 102),
                Size = new Size(220, 25),
                UseSystemPasswordChar = true
            };

            var lblFullName = new Label { Text = "ФИО:", Location = new Point(40, 145), AutoSize = true };
            txtFullName = new TextBox { Location = new Point(160, 142), Size = new Size(220, 25) };
            // Запрет ввода цифр в ФИО  
            txtFullName.KeyPress += TxtFullName_KeyPress;

            btnCreateAccount = new Button
            {
                Text = "Создать аккаунт",
                Location = new Point(60, 195),
                Size = new Size(160, 35)
            };
            btnCreateAccount.Click += BtnCreateAccount_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(240, 195),
                Size = new Size(120, 35),
                DialogResult = DialogResult.Cancel
            };
            this.CancelButton = btnCancel;
            this.AcceptButton = btnCreateAccount;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblFullName);
            this.Controls.Add(txtFullName);
            this.Controls.Add(btnCreateAccount);
            this.Controls.Add(btnCancel);
        }

        private void TxtFullName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Блокируем ввод цифр  
            if (char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void BtnCreateAccount_Click(object sender, EventArgs e)
        {
            string login = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (fullName.Any(char.IsDigit))
            {
                MessageBox.Show("ФИО не должно содержать цифры.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DataStore.Users.Exists(u => u.Username.Equals(login, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Пользователь с таким именем уже существует.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Регистрируем всегда как клиента  
            var user = new User
            {
                Id = DataStore.NextUserId++,
                Username = login,
                Password = password,
                FullName = fullName,
                Role = UserRole.Client
            };
            DataStore.Users.Add(user);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
