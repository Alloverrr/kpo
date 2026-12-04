using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Models;

namespace FitnessClubApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly AppContext _ctx;

        private Label lblUserInfo = null!;
        private Button btnSave = null!;
        private Button btnLogout = null!;
        private TabControl tabMain = null!;

        private TabPage tabSchedule = null!;
        private ListBox lstSessions = null!;
        private Button btnBook = null!;
        private Button btnCancelBooking = null!;

        public bool LogoutRequested { get; private set; }

        public MainForm(AppContext ctx)
        {
            _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
            InitializeComponent();
            ConfigureLayout();
            BuildScheduleTab();
            BindUserHeader();
            RefreshSchedule();
        }

        private void ConfigureLayout()
        {
            Text = "Фитнес-клуб — Панель управления";
            Size = new Size(860, 540);
            MinimumSize = new Size(720, 420);
            StartPosition = FormStartPosition.CenterScreen;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(12, 8, 12, 8)
            };

            lblUserInfo = new Label
            {
                AutoSize = true,
                Location = new Point(12, 14),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            btnSave = new Button
            {
                Text = "Сохранить",
                Size = new Size(95, 28),
                Location = new Point(625, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnSave.Click += (_, _) =>
            {
                _ctx.SaveAll();
                MessageBox.Show("Данные сохранены.", "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnLogout = new Button
            {
                Text = "Выйти",
                Size = new Size(95, 28),
                Location = new Point(730, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.Click += (_, _) =>
            {
                _ctx.Auth.Logout();
                LogoutRequested = true;
                Close();
            };

            topPanel.Controls.AddRange([lblUserInfo, btnSave, btnLogout]);

            tabMain = new TabControl
            {
                Dock = DockStyle.Fill
            };

            tabSchedule = new TabPage("Расписание");
            tabMain.TabPages.Add(tabSchedule);

            Controls.Add(tabMain);
            Controls.Add(topPanel);
        }

        private void BuildScheduleTab()
        {
            lstSessions = new ListBox
            {
                Location = new Point(20, 20),
                Size = new Size(560, 380),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnBook = new Button
            {
                Text = "Записаться",
                Location = new Point(605, 20),
                Size = new Size(190, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnBook.Click += BtnBook_Click;

            btnCancelBooking = new Button
            {
                Text = "Отменить запись",
                Location = new Point(605, 64),
                Size = new Size(190, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnCancelBooking.Click += BtnCancelBooking_Click;

            tabSchedule.Controls.AddRange([lstSessions, btnBook, btnCancelBooking]);
        }

        private void BindUserHeader()
        {
            var user = _ctx.Auth.CurrentUser;
            lblUserInfo.Text = user != null
                ? $"{user.FullName}  |  Роль: {user.Role}"
                : "Гость";
        }

        private Client? GetCurrentClient()
        {
            var user = _ctx.Auth.CurrentUser;
            if (user == null) return null;
            return _ctx.State.Users.OfType<Client>().FirstOrDefault(c => c.Id == user.Id);
        }

        private void RefreshSchedule()
        {
            lstSessions.Items.Clear();
            foreach (TrainingSession s in _ctx.State.Sessions)
            {
                int free = _ctx.Schedule.GetFreeSpots(s);
                lstSessions.Items.Add($"{s.StartTime:dd.MM HH:mm} | {s.Title} ({s.HallName}) — мест: {free}/{s.MaxParticipants}");
            }
        }

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (lstSessions.SelectedIndex < 0) return;

            var client = GetCurrentClient();
            if (client == null)
            {
                MessageBox.Show("Записываться на тренировки может только клиент.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TrainingSession session = _ctx.State.Sessions[lstSessions.SelectedIndex];
            try
            {
                _ctx.Schedule.BookSession(client, session);
                MessageBox.Show("Вы записаны на тренировку.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshSchedule();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancelBooking_Click(object? sender, EventArgs e)
        {
            if (lstSessions.SelectedIndex < 0) return;

            var client = GetCurrentClient();
            if (client == null)
            {
                MessageBox.Show("Отменять запись может только клиент.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TrainingSession session = _ctx.State.Sessions[lstSessions.SelectedIndex];
            Booking? booking = _ctx.State.Bookings
                .FirstOrDefault(b => b.ClientId == client.Id && b.SessionId == session.Id);

            if (booking == null)
            {
                MessageBox.Show("Запись на это занятие не найдена.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _ctx.Schedule.CancelBooking(booking);
                RefreshSchedule();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}