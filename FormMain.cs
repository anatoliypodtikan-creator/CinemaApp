using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaApp.Models;

namespace CinemaApp.Forms
{
    public class FormMain : Form
    {
        private User _currentUser;
        private Label lblUser;
        private FlowLayoutPanel flowMovies;
        private Button btnHistory, btnLogout;

        public FormMain(User user)
        {
            _currentUser = user;
            InitializeComponent();
            LoadMovies();
            CheckNotifications();
        }

        private void InitializeComponent()
        {
            this.Text = "Афиша кинотеатра";
            this.ClientSize = new Size(980, 660);
            this.MinimumSize = new Size(760, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(32, 32, 38);
            this.ForeColor = Color.WhiteSmoke;

            var topPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(15, 0, 15, 0) };
            lblUser = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.WhiteSmoke,
                Text = $"Афиша  •  {_currentUser.FullName} " +
                       $"({(_currentUser.Role == UserRole.Admin ? "администратор" : "клиент")})"
            };
            topPanel.Controls.Add(lblUser);

            flowMovies = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(32, 32, 38),
                WrapContents = true
            };

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                Padding = new Padding(15, 12, 15, 12)
            };

            btnHistory = new Button { Text = "История покупок", Dock = DockStyle.Left, Width = 170 };
            btnHistory.Click += (s, e) => new FormHistory(_currentUser).ShowDialog(this);

            btnLogout = new Button { Text = "Выйти", Dock = DockStyle.Right, Width = 130 };
            btnLogout.Click += (s, e) => this.Close();

            bottomPanel.Controls.Add(btnHistory);
            bottomPanel.Controls.Add(btnLogout);

            this.Controls.Add(flowMovies);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(topPanel);
        }

        private void LoadMovies()
        {
            flowMovies.Controls.Clear();
            flowMovies.SuspendLayout();

            foreach (var film in DataStore.Films)
                flowMovies.Controls.Add(CreateFilmCard(film));

            flowMovies.ResumeLayout();
        }

        private Panel CreateFilmCard(Film film)
        {
            const int cardW = 195, cardH = 320, posterW = 179, posterH = 235;

            var card = new Panel
            {
                Size = new Size(cardW, cardH),
                Margin = new Padding(10),
                BackColor = Color.FromArgb(45, 45, 52),
                Cursor = Cursors.Hand
            };

            var pb = new PictureBox
            {
                Location = new Point(8, 8),
                Size = new Size(posterW, posterH),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = film.Poster,
                BackColor = Color.Black,
                Cursor = Cursors.Hand
            };

            var lblTitle = new Label
            {
                Text = film.Title,
                Location = new Point(8, posterH + 14),
                Size = new Size(posterW, 34),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.WhiteSmoke,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            var next = DataStore.Sessions
                .Where(s => s.Film.Id == film.Id && s.StartTime >= DateTime.Now)
                .OrderBy(s => s.StartTime)
                .FirstOrDefault();

            var lblInfo = new Label
            {
                Text = next != null
                    ? $"{next.StartTime:dd.MM HH:mm}  •  {next.Price:0} ₽"
                    : "Сеансов нет",
                Location = new Point(8, posterH + 52),
                Size = new Size(posterW, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightGray,
                Cursor = Cursors.Hand
            };

            EventHandler open = (s, e) => OpenFilm(film);
            card.Click += open;
            pb.Click += open;
            lblTitle.Click += open;
            lblInfo.Click += open;

            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(70, 70, 80);
            card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(45, 45, 52);

            card.Controls.Add(pb);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblInfo);
            return card;
        }

        private void OpenFilm(Film film)
        {
            using (var details = new FormFilmDetails(film, _currentUser))
                details.ShowDialog(this);

            LoadMovies(); // могли купить билеты — обновляем данные на плитках  
        }

        private void CheckNotifications()
        {
            var unread = DataStore.Notifications
                .Where(n => n.UserId == _currentUser.Id && !n.IsRead)
                .ToList();

            if (unread.Count > 0)
            {
                MessageBox.Show("У вас есть новые уведомления:\n\n" +
                                string.Join("\n\n", unread.Select(n => n.Message)),
                                "Уведомления", MessageBoxButtons.OK, MessageBoxIcon.Information);

                foreach (var n in unread) n.IsRead = true;
            }
        }
    }
}
