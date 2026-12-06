using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Enums;

namespace FitnessClubApp.Controls
{
    public class TrainerControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private ListBox lstTrainerSessions = null!;
        private ListBox lstSessionBookings = null!;
        private Button btnMarkAttended = null!;

        public event Action? DataChanged;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScroll = true;
            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(16)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblSessions = new Label
            {
                Text = "Мои занятия:",
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            var lblBookings = new Label
            {
                Text = "Записанные клиенты:",
                AutoSize = true,
                Margin = new Padding(8, 0, 0, 6)
            };

            lstTrainerSessions = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F)
            };
            lstTrainerSessions.SelectedIndexChanged += (_, _) => RefreshBookings();

            var rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(8, 0, 0, 0)
            };
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lstSessionBookings = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 0, 0, 10)
            };

            btnMarkAttended = new Button
            {
                Text = "Отметить посещение",
                Size = new Size(200, 36)
            };
            btnMarkAttended.Click += BtnMarkAttended_Click;

            rightPanel.Controls.Add(lstSessionBookings, 0, 0);
            rightPanel.Controls.Add(btnMarkAttended, 0, 1);

            grid.Controls.Add(lblSessions, 0, 0);
            grid.Controls.Add(lblBookings, 1, 0);
            grid.Controls.Add(lstTrainerSessions, 0, 1);
            grid.Controls.Add(rightPanel, 1, 1);

            Controls.Add(grid);
        }

        public void RefreshData()
        {
            if (lstTrainerSessions == null) return;

            lstTrainerSessions.Items.Clear();
            if (_ctx.Auth.CurrentUser is not { Role: UserRole.Trainer } user) return;

            foreach (var s in _ctx.State.Sessions.Where(s => s.TrainerId == user.Id))
            {
                lstTrainerSessions.Items.Add($"{s.StartTime:dd.MM HH:mm} | {s.Title} ({s.HallName})");
            }

            if (lstTrainerSessions.Items.Count > 0 && lstTrainerSessions.SelectedIndex < 0)
                lstTrainerSessions.SelectedIndex = 0;

            RefreshBookings();
        }

        private void RefreshBookings()
        {
            lstSessionBookings.Items.Clear();
            if (_ctx.Auth.CurrentUser is not { Role: UserRole.Trainer } user || lstTrainerSessions.SelectedIndex < 0)
                return;

            var mySessions = _ctx.State.Sessions.Where(s => s.TrainerId == user.Id).ToList();
            var session = mySessions[lstTrainerSessions.SelectedIndex];
            var bookings = _ctx.State.Bookings.Where(b => b.SessionId == session.Id).ToList();

            foreach (var b in bookings)
            {
                var client = _ctx.State.Users.FirstOrDefault(u => u.Id == b.ClientId);
                string clientName = client?.FullName ?? b.ClientId.ToString();
                lstSessionBookings.Items.Add($"{clientName} — {b.Status}");
            }
        }

        private void BtnMarkAttended_Click(object? sender, EventArgs e)
        {
            if (_ctx.Auth.CurrentUser is not { Role: UserRole.Trainer } user ||
                lstTrainerSessions.SelectedIndex < 0 ||
                lstSessionBookings.SelectedIndex < 0)
                return;

            var mySessions = _ctx.State.Sessions.Where(s => s.TrainerId == user.Id).ToList();
            var session = mySessions[lstTrainerSessions.SelectedIndex];
            var bookings = _ctx.State.Bookings.Where(b => b.SessionId == session.Id).ToList();
            var booking = bookings[lstSessionBookings.SelectedIndex];

            try
            {
                _ctx.Attendance.MarkAttendance(booking, true);
                RefreshBookings();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}