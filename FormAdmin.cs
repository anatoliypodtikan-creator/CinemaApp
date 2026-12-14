using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaApp.Models;

namespace CinemaApp.Forms
{
    public class FormAdmin : Form
    {
        private ListBox listBoxFilms;
        private TextBox txtFilmTitle, txtGenre, txtDescription;
        private NumericUpDown numericDuration, numericPrice;
        private DateTimePicker dateTimePicker;
        private ComboBox comboBoxHall;
        private Button btnAddFilm, btnAddSession;
        private PictureBox picPosterPreview;
        private Image _chosenPoster;
        private DataGridView dataGridViewSessions, dataGridViewAllTickets;

        public FormAdmin()
        {
            InitializeComponent();
            LoadFilms();
            LoadSessions();
            LoadTickets();
            comboBoxHall.DataSource = DataStore.Halls;
            comboBoxHall.DisplayMember = "Name";
        }

        private void InitializeComponent()
        {
            this.Text = "Панель администратора";
            this.ClientSize = new Size(1000, 780);
            this.MinimumSize = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ---------- Добавить фильм ----------
            var groupFilm = new GroupBox
            {
                Text = "Добавить фильм",
                Location = new Point(20, 20),
                Size = new Size(480, 310),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            var lblTitle = new Label { Text = "Название:", Location = new Point(15, 30), AutoSize = true };
            txtFilmTitle = new TextBox { Location = new Point(120, 27), Size = new Size(200, 25) };

            var lblGenre = new Label { Text = "Жанр:", Location = new Point(15, 70), AutoSize = true };
            txtGenre = new TextBox { Location = new Point(120, 67), Size = new Size(200, 25) };

            var lblDuration = new Label { Text = "Длительность, мин:", Location = new Point(15, 110), AutoSize = true };
            numericDuration = new NumericUpDown
            {
                Location = new Point(150, 107),
                Size = new Size(70, 25),
                Minimum = 1,
                Maximum = 500,
                Value = 120
            };

            var lblDescription = new Label { Text = "Описание:", Location = new Point(15, 150), AutoSize = true };
            txtDescription = new TextBox
            {
                Location = new Point(120, 147),
                Size = new Size(200, 70),
                Multiline = true
            };

            btnAddFilm = new Button
            {
                Text = "Добавить фильм",
                Location = new Point(120, 235),
                Size = new Size(200, 32)
            };
            btnAddFilm.Click += BtnAddFilm_Click;

            picPosterPreview = new PictureBox
            {
                Location = new Point(340, 30),
                Size = new Size(120, 170),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.Gainsboro
            };

            var btnChoosePoster = new Button
            {
                Text = "Выбрать фото…",
                Location = new Point(340, 208),
                Size = new Size(120, 32)
            };
            btnChoosePoster.Click += BtnChoosePoster_Click;

            groupFilm.Controls.AddRange(new Control[]
            {
                lblTitle, txtFilmTitle, lblGenre, txtGenre,
                lblDuration, numericDuration, lblDescription, txtDescription,
                btnAddFilm, picPosterPreview, btnChoosePoster
            });

            // ---------- Список фильмов ----------
            var groupFilmsList = new GroupBox
            {
                Text = "Список фильмов",
                Location = new Point(520, 20),
                Size = new Size(460, 310),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            listBoxFilms = new ListBox
            {
                Location = new Point(15, 30),
                Size = new Size(430, 265),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            groupFilmsList.Controls.Add(listBoxFilms);

            // ---------- Добавить сеанс ----------
            var groupSession = new GroupBox
            {
                Text = "Добавить сеанс",
                Location = new Point(20, 345),
                Size = new Size(960, 115),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var lblSessionHall = new Label { Text = "Зал:", Location = new Point(15, 30), AutoSize = true };
            comboBoxHall = new ComboBox
            {
                Location = new Point(55, 27),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblDateTime = new Label { Text = "Дата и время:", Location = new Point(280, 30), AutoSize = true };
            dateTimePicker = new DateTimePicker
            {
                Location = new Point(380, 27),
                Size = new Size(180, 25),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };

            var lblPrice = new Label { Text = "Цена:", Location = new Point(585, 30), AutoSize = true };
            numericPrice = new NumericUpDown
            {
                Location = new Point(630, 27),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 10000,
                DecimalPlaces = 2,
                Value = 300
            };

            btnAddSession = new Button
            {
                Text = "Добавить сеанс",
                Location = new Point(760, 27),
                Size = new Size(180, 32)
            };
            btnAddSession.Click += BtnAddSession_Click;

            var lblSessionHint = new Label
            {
                Text = "Фильм для сеанса — выберите в списке справа сверху.",
                Location = new Point(15, 70),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8, FontStyle.Italic)
            };

            groupSession.Controls.AddRange(new Control[]
            {
                lblSessionHall, comboBoxHall, lblDateTime, dateTimePicker,
                lblPrice, numericPrice, btnAddSession, lblSessionHint
            });

            // ---------- Вкладки ----------
            var tabControl = new TabControl
            {
                Location = new Point(20, 475),
                Size = new Size(960, 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            var tabSessions = new TabPage("Сеансы");
            dataGridViewSessions = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            tabSessions.Controls.Add(dataGridViewSessions);

            var tabTickets = new TabPage("Все билеты");
            var panelTickets = new Panel { Dock = DockStyle.Fill };

            dataGridViewAllTickets = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            var btnCancelTicket = new Button { Text = "Отменить билет", Dock = DockStyle.Bottom, Height = 35 };
            btnCancelTicket.Click += BtnCancelTicket_Click;

            panelTickets.Controls.Add(dataGridViewAllTickets);
            panelTickets.Controls.Add(btnCancelTicket);
            tabTickets.Controls.Add(panelTickets);

            tabControl.TabPages.Add(tabSessions);
            tabControl.TabPages.Add(tabTickets);

            var btnLogout = new Button
            {
                Text = "Выйти",
                Location = new Point(20, 738),
                Size = new Size(160, 32),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnLogout.Click += (s, e) => this.Close();

            this.Controls.Add(groupFilm);
            this.Controls.Add(groupFilmsList);
            this.Controls.Add(groupSession);
            this.Controls.Add(tabControl);
            this.Controls.Add(btnLogout);
        }

        // ---------- Загрузка данных ----------
        private void LoadFilms()
        {
            listBoxFilms.DataSource = null;
            listBoxFilms.DataSource = DataStore.Films;
            listBoxFilms.DisplayMember = "Title";
        }

        private void LoadSessions()
        {
            dataGridViewSessions.DataSource = DataStore.Sessions
                .Select(s => new
                {
                    s.Id,
                    Фильм = s.Film.Title,
                    Зал = s.Hall.Name,
                    Начало = s.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    Цена = s.Price,
                    Свободных = s.Hall.Rows * s.Hall.Columns - s.SeatMap.Sum(r => r.Count(x => x))
                })
                .ToList();
        }

        private void LoadTickets()
        {
            dataGridViewAllTickets.DataSource = DataStore.AllBookings
                .Select(b => new
                {
                    b.Id,
                    Клиент = b.User.FullName,
                    Фильм = b.Session.Film.Title,
                    Дата = b.Session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    Зал = b.Session.Hall.Name,
                    Ряд = b.Row + 1,
                    Место = b.Column + 1,
                    Оплачен = b.IsPaid ? "Да" : "Нет"
                })
                .ToList();
        }

        // ---------- Выбор постера ----------
        private void BtnChoosePoster_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Выберите постер фильма";
                dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _chosenPoster = PosterHelper.LoadFromFile(dlg.FileName);
                    picPosterPreview.Image = _chosenPoster;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось загрузить изображение: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------- Добавление фильма ----------
        private void BtnAddFilm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilmTitle.Text) ||
                string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Заполните название и жанр.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = txtFilmTitle.Text.Trim();
            string genre = txtGenre.Text.Trim();

            var film = new Film
            {
                Id = DataStore.NextFilmId++,
                Title = title,
                Genre = genre,
                DurationMinutes = (int)numericDuration.Value,
                Description = txtDescription.Text.Trim(),
                Poster = _chosenPoster != null
                            ? new Bitmap(_chosenPoster)                    // добавленное фото  
                            : PosterHelper.CreatePlaceholder(title, genre, DataStore.Films.Count)
            };

            DataStore.Films.Add(film);

            // сброс формы  
            _chosenPoster = null;
            picPosterPreview.Image = null;
            txtFilmTitle.Clear();
            txtGenre.Clear();
            txtDescription.Clear();

            LoadFilms();
            MessageBox.Show("Фильм добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- Добавление сеанса ----------
        private void BtnAddSession_Click(object sender, EventArgs e)
        {
            if (listBoxFilms.SelectedItem is Film film && comboBoxHall.SelectedItem is Hall hall)
            {
                var session = new Session
                {
                    Id = DataStore.NextSessionId++,
                    Film = film,
                    Hall = hall,
                    StartTime = dateTimePicker.Value,
                    Price = numericPrice.Value
                };
                session.InitSeatMap();
                DataStore.Sessions.Add(session);
                LoadSessions();
                MessageBox.Show("Сеанс добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите фильм в списке справа и зал.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------- Отмена билета ----------
        private void BtnCancelTicket_Click(object sender, EventArgs e)
        {
            if (dataGridViewAllTickets.CurrentRow == null) return;

            int id = (int)dataGridViewAllTickets.CurrentRow.Cells["Id"].Value;
            var booking = DataStore.AllBookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return;

            if (MessageBox.Show($"Отменить билет клиента {booking.User.FullName}?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int userId = booking.User.Id;
            string film = booking.Session.Film.Title;
            string time = booking.Session.StartTime.ToString("dd.MM.yyyy HH:mm");
            int row = booking.Row + 1, col = booking.Column + 1;

            DataStore.CancelBooking(booking);

            DataStore.Notifications.Add(new Notification
            {
                UserId = userId,
                Message = $"Ваш билет на фильм \"{film}\" (ряд {row}, место {col}, " +
                          $"сеанс {time}) отменён администратором.",
                IsRead = false
            });

            LoadTickets();
            LoadSessions();
            MessageBox.Show("Билет отменён, уведомление отправлено клиенту.",
                "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
