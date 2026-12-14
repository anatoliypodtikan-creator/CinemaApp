using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaApp.Models;

namespace CinemaApp.Forms
{
    public class FormFilmDetails : Form
    {
        private Film _film;
        private User _user;
        private PictureBox picPoster;
        private Label lblTitle, lblGenre, lblDuration, lblDescription;
        private DataGridView gridSessions;
        private Button btnBuy, btnBack;

        public FormFilmDetails(Film film, User user)
        {
            _film = film;
            _user = user;
            InitializeComponent();
            LoadSessions();
        }

        private void InitializeComponent()
        {
            this.Text = "Фильм — " + _film.Title;
            this.ClientSize = new Size(880, 560);
            this.MinimumSize = new Size(800, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 245, 245);

            picPoster = new PictureBox
            {
                Location = new Point(20, 20),
                Size = new Size(300, 420),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Image = _film.Poster
            };

            lblTitle = new Label
            {
                Text = _film.Title,
                Location = new Point(340, 20),
                Size = new Size(520, 60),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoEllipsis = true
            };

            lblGenre = new Label
            {
                Text = "Жанр: " + _film.Genre,
                Location = new Point(340, 82),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.DimGray
            };

            lblDuration = new Label
            {
                Text = $"Длительность: {_film.DurationMinutes} мин.",
                Location = new Point(340, 108),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.DimGray
            };

            lblDescription = new Label
            {
                Text = string.IsNullOrWhiteSpace(_film.Description)
                        ? "Описание отсутствует." : _film.Description,
                Location = new Point(340, 140),
                Size = new Size(520, 80),
                Font = new Font("Segoe UI", 10)
            };

            var lblSessions = new Label
            {
                Text = "Сеансы:",
                Location = new Point(340, 228),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            gridSessions = new DataGridView
            {
                Location = new Point(340, 256),
                Size = new Size(520, 210),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            btnBuy = new Button
            {
                Text = "Купить билет",
                Location = new Point(340, 485),
                Size = new Size(170, 40)
            };
            btnBuy.Click += BtnBuy_Click;

            btnBack = new Button
            {
                Text = "Назад",
                Location = new Point(750, 485),
                Size = new Size(110, 40),
                DialogResult = DialogResult.Cancel
            };
            this.CancelButton = btnBack;

            this.Controls.Add(picPoster);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblGenre);
            this.Controls.Add(lblDuration);
            this.Controls.Add(lblDescription);
            this.Controls.Add(lblSessions);
            this.Controls.Add(gridSessions);
            this.Controls.Add(btnBuy);
            this.Controls.Add(btnBack);
        }

        private void LoadSessions()
        {
            var list = DataStore.Sessions
                .Where(s => s.Film.Id == _film.Id)
                .OrderBy(s => s.StartTime)
                .Select(s => new
                {
                    s.Id,
                    Начало = s.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    Зал = s.Hall.Name,
                    Цена = s.Price,
                    Свободных = s.Hall.Rows * s.Hall.Columns - s.SeatMap.Sum(r => r.Count(x => x))
                })
                .ToList();

            gridSessions.DataSource = list;
            if (gridSessions.Columns.Contains("Id"))
                gridSessions.Columns["Id"].Visible = false;

            btnBuy.Enabled = list.Count > 0;
        }

        private void BtnBuy_Click(object sender, EventArgs e)
        {
            if (gridSessions.CurrentRow == null) return;

            int id = (int)gridSessions.CurrentRow.Cells["Id"].Value;
            var session = DataStore.Sessions.FirstOrDefault(s => s.Id == id);
            if (session == null) return;

            if (session.StartTime < DateTime.Now)
            {
                MessageBox.Show("Этот сеанс уже прошёл.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var seatForm = new FormSeatSelection(session, _user))
            {
                if (seatForm.ShowDialog(this) == DialogResult.OK)
                    LoadSessions(); // обновить число свободных мест  
            }
        }
    }
}
