using System;
using System.Drawing;
using System.Windows.Forms;
using CinemaApp.Models;

namespace CinemaApp.Forms
{
    public class FormEnter : Form
    {
        private Button btnLogin;
        private Button btnExit;
        private Label lblHint;

        public FormEnter()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Кинотеатр – вход";
            this.Size = new Size(420, 330);
            this.MinimumSize = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label
            {
                Text = "Добро пожаловать в кинотеатр!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 40),
                AutoSize = true
            };

            btnLogin = new Button
            {
                Text = "Вход",
                Location = new Point(130, 120),
                Size = new Size(160, 45),
                Font = new Font("Segoe UI", 10)
            };
            btnLogin.Click += BtnLogin_Click;

            btnExit = new Button
            {
                Text = "Выход",
                Location = new Point(130, 190),
                Size = new Size(160, 45),
                Font = new Font("Segoe UI", 10)
            };
            btnExit.Click += (s, e) => this.Close();

            // Комментарий с учётными данными администратора в правом нижнем углу  
            lblHint = new Label
            {
                Text = "Администратор: admin / 12345678",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            // Размещаем после загрузки формы, чтобы точно узнать её ширину  
            this.Load += (s, e) =>
            {
                lblHint.Location = new Point(
                    this.ClientSize.Width - lblHint.Width - 10,
                    this.ClientSize.Height - lblHint.Height - 8);
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnExit);
            this.Controls.Add(lblHint);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var loginForm = new FormLogin();
            if (loginForm.ShowDialog() != DialogResult.OK) return;

            this.Hide();

            // Роль определяется по учётной записи, а не по кнопке  
            if (loginForm.CurrentUser.Role == UserRole.Admin)
                new FormAdmin().ShowDialog();
            else
                new FormMain(loginForm.CurrentUser).ShowDialog();

            this.Show();
        }
    }
}
