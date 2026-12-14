using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaApp.Models;
using System.IO;
using System.Text;

namespace CinemaApp.Forms
{
    public class FormSeatSelection : Form
    {
        private Session _session;
        private User _user;
        private Label lblFilm, lblTime, lblHall, lblStatus;
        private Panel panelSeats;
        private Button btnPay, btnCancelSelection;
        private Button[,] _seatButtons;

        private int? _selectedRow = null;
        private int? _selectedCol = null;

        public FormSeatSelection(Session session, User user)
        {
            _session = session;
            _user = user;
            InitializeComponent();
            CreateSeatMap();
        }

        private void InitializeComponent()
        {
            this.Text = "Выбор места";
            this.Size = new Size(640, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(560, 480);

            lblFilm = new Label { Text = "Фильм: " + _session.Film.Title, Location = new Point(20, 15), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true };
            lblTime = new Label { Text = "Время: " + _session.StartTime.ToString("dd.MM.yyyy HH:mm"), Location = new Point(20, 40), AutoSize = true };
            lblHall = new Label { Text = "Зал: " + _session.Hall.Name, Location = new Point(20, 65), AutoSize = true };

            panelSeats = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(600, 260),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblStatus = new Label
            {
                Text = "Выберите место",
                Location = new Point(20, 372),
                ForeColor = Color.DarkGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnCancelSelection = new Button
            {
                Text = "Отменить выбор",
                Location = new Point(260, 365),
                Size = new Size(115, 35),
                Enabled = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnCancelSelection.Click += BtnCancelSelection_Click;

            btnPay = new Button
            {
                Text = "Оплатить",
                Location = new Point(385, 365),
                Size = new Size(115, 35),
                Enabled = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnPay.Click += BtnPay_Click;

            var btnClose = new Button
            {
                Text = "Назад",
                Location = new Point(510, 365),
                Size = new Size(110, 35),
                DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            this.CancelButton = btnClose;

            this.Controls.Add(lblFilm);
            this.Controls.Add(lblTime);
            this.Controls.Add(lblHall);
            this.Controls.Add(panelSeats);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnCancelSelection);
            this.Controls.Add(btnPay);
            this.Controls.Add(btnClose);
        }
        private void CreateSeatMap()
        {
            int rows = _session.Hall.Rows;
            int cols = _session.Hall.Columns;
            _seatButtons = new Button[rows, cols];

            panelSeats.Controls.Clear();
            int startX = 20, startY = 20, btnSize = 30, gap = 5;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var btn = new Button
                    {
                        Size = new Size(btnSize, btnSize),
                        Location = new Point(startX + c * (btnSize + gap), startY + r * (btnSize + gap)),
                        Tag = new Tuple<int, int>(r, c),
                        BackColor = _session.SeatMap[r][c] ? Color.Red : Color.Green,
                        Enabled = !_session.SeatMap[r][c]
                    };
                    btn.Click += BtnSeat_Click;
                    panelSeats.Controls.Add(btn);
                    _seatButtons[r, c] = btn;
                }
            }

            panelSeats.AutoScrollMinSize = new Size(startX + cols * (btnSize + gap) + 20, startY + rows * (btnSize + gap) + 20);
        }

        private void BtnSeat_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var pos = (Tuple<int, int>)btn.Tag;
            int row = pos.Item1;
            int col = pos.Item2;

            if (_selectedRow == row && _selectedCol == col)
            {
                _selectedRow = null;
                _selectedCol = null;
                btn.BackColor = Color.Green;
                lblStatus.Text = "Выберите место";
                btnPay.Enabled = false;
                btnCancelSelection.Enabled = false;
                return;
            }

            if (_selectedRow.HasValue && _selectedCol.HasValue)
            {
                var prevBtn = _seatButtons[_selectedRow.Value, _selectedCol.Value];
                prevBtn.BackColor = Color.Green;
            }

            _selectedRow = row;
            _selectedCol = col;
            btn.BackColor = Color.Orange;
            lblStatus.Text = $"Выбрано место: ряд {row + 1}, место {col + 1}";
            btnPay.Enabled = true;
            btnCancelSelection.Enabled = true;
        }

        private void BtnCancelSelection_Click(object sender, EventArgs e)
        {
            if (_selectedRow.HasValue && _selectedCol.HasValue)
            {
                var btn = _seatButtons[_selectedRow.Value, _selectedCol.Value];
                btn.BackColor = Color.Green;
                _selectedRow = null;
                _selectedCol = null;
                lblStatus.Text = "Выберите место";
                btnPay.Enabled = false;
                btnCancelSelection.Enabled = false;
            }
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (!_selectedRow.HasValue || !_selectedCol.HasValue) return;

            bool success = _session.BookSeat(_selectedRow.Value, _selectedCol.Value, _user);
            if (!success)
            {
                MessageBox.Show("Это место уже занято.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var booking = _session.Bookings.Last(b =>
                b.Row == _selectedRow.Value &&
                b.Column == _selectedCol.Value &&
                b.User.Id == _user.Id);

            booking.IsPaid = true;
            DataStore.AllBookings.Add(booking);

            MessageBox.Show(
                $"Оплата прошла успешно! Номер билета: {booking.Id}\n" +
                $"Фильм: {_session.Film.Title}\n" +
                $"Время: {_session.StartTime:dd.MM.yyyy HH:mm}\n" +
                $"Ряд {booking.Row + 1}, место {booking.Column + 1}",
                "Билет оплачен", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Спрашиваем, нужно ли сохранить билет в txt  
            var answer = MessageBox.Show(
                "Сохранить билет в текстовый файл (.txt)?",
                "Сохранение билета",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
                SaveTicketToFile(booking);

            DialogResult = DialogResult.OK;
            Close();
        }
        private void SaveTicketToFile(Booking booking)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Сохранить билет";
                dlg.Filter = "Текстовый файл (*.txt)|*.txt";
                dlg.FileName = $"Билет_{booking.Id}_{DateTime.Now:yyyyMMdd_HHmm}.txt";
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                var sb = new StringBuilder();
                sb.AppendLine("==================================================");
                sb.AppendLine("                 КИНОТЕАТР");
                sb.AppendLine("                ЭЛЕКТРОННЫЙ БИЛЕТ");
                sb.AppendLine("==================================================");
                sb.AppendLine();
                sb.AppendLine($"Номер билета:      {booking.Id}");
                sb.AppendLine($"Дата покупки:      {booking.BookingTime:dd.MM.yyyy HH:mm}");
                sb.AppendLine($"Статус:            {(booking.IsPaid ? "ОПЛАЧЕН" : "НЕ ОПЛАЧЕН")}");
                sb.AppendLine();
                sb.AppendLine("--------------------- ФИЛЬМ ----------------------");
                sb.AppendLine($"Название:          {booking.Session.Film.Title}");
                sb.AppendLine($"Жанр:              {booking.Session.Film.Genre}");
                sb.AppendLine($"Длительность:      {booking.Session.Film.DurationMinutes} мин.");
                sb.AppendLine();
                sb.AppendLine("--------------------- СЕАНС ----------------------");
                sb.AppendLine($"Дата и время:      {booking.Session.StartTime:dd.MM.yyyy HH:mm}");
                sb.AppendLine($"Зал:               {booking.Session.Hall.Name}");
                sb.AppendLine();
                sb.AppendLine("--------------------- МЕСТО ----------------------");
                sb.AppendLine($"Ряд:               {booking.Row + 1}");
                sb.AppendLine($"Место:             {booking.Column + 1}");
                sb.AppendLine();
                sb.AppendLine("--------------------- КЛИЕНТ ---------------------");
                sb.AppendLine($"ФИО:               {booking.User.FullName}");
                sb.AppendLine($"Логин:             {booking.User.Username}");
                sb.AppendLine();
                sb.AppendLine("--------------------- ОПЛАТА ---------------------");
                sb.AppendLine($"Цена билета:       {booking.Session.Price:0.00} руб.");
                sb.AppendLine($"Итого:             {booking.Session.Price:0.00} руб.");
                sb.AppendLine();
                sb.AppendLine("==================================================");
                sb.AppendLine("  Билет необходимо предъявить на входе в зал.");
                sb.AppendLine("  Возврат билета возможен до начала сеанса.");
                sb.AppendLine("==================================================");

                try
                {
                    // UTF-8 с BOM — Блокнот корректно откроет кириллицу  
                    File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));

                    MessageBox.Show($"Билет сохранён:\n{dlg.FileName}", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось сохранить билет: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
