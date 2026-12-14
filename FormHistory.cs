using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaApp.Models;
using System.IO;
using System.Text;


namespace CinemaApp.Forms
{
    public class FormHistory : Form
    {
        private User _user;
        private DataGridView dataGridViewHistory;
        private Button btnCancelTicket;
        private Button btnBack;

        public FormHistory(User user)
        {
            _user = user;
            InitializeComponent();
            LoadHistory();
        }

        private void InitializeComponent()
        {
            this.Text = "История покупок";
            this.Size = new Size(880, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(650, 400);

            dataGridViewHistory = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(820, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnCancelTicket = new Button
            {
                Text = "Вернуть билет",
                Location = new Point(20, 375),
                Size = new Size(150, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnCancelTicket.Click += BtnCancelTicket_Click;

            btnBack = new Button
            {
                Text = "Назад",
                Location = new Point(690, 375),
                Size = new Size(150, 35),
                DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            var btnSaveTicket = new Button
            {
                Text = "Сохранить билет",
                Location = new Point(190, 375),
                Size = new Size(160, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnSaveTicket.Click += BtnSaveTicket_Click;
            this.Controls.Add(btnSaveTicket);


            this.CancelButton = btnBack; // Esc тоже закрывает

            this.Controls.Add(dataGridViewHistory);
            this.Controls.Add(btnCancelTicket);
            this.Controls.Add(btnBack);
        }

        private void LoadHistory()
        {
            var query = _user.Role == UserRole.Admin
                ? DataStore.AllBookings
                : DataStore.AllBookings.Where(b => b.User.Id == _user.Id);

            dataGridViewHistory.DataSource = query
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

        private void BtnCancelTicket_Click(object sender, EventArgs e)
        {
            if (dataGridViewHistory.CurrentRow == null) return;

            int id = (int)dataGridViewHistory.CurrentRow.Cells["Id"].Value;
            var booking = DataStore.AllBookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return;

            if (booking.Session.StartTime < DateTime.Now)
            {
                MessageBox.Show("Нельзя вернуть билет на прошедший сеанс.", "Отмена",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_user.Role != UserRole.Admin && booking.User.Id != _user.Id)
            {
                MessageBox.Show("Вы не можете вернуть чужой билет.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы действительно хотите вернуть билет?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataStore.CancelBooking(booking);
                LoadHistory();
            }
        }
        private void BtnSaveTicket_Click(object sender, EventArgs e)
        {
            if (dataGridViewHistory.CurrentRow == null) return;

            int id = (int)dataGridViewHistory.CurrentRow.Cells["Id"].Value;
            var booking = DataStore.AllBookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return;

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
