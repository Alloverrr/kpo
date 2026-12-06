using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls
{
    public class ScheduleControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private ListBox lstSessions = null!;
        private Button btnBook = null!;
        private Button btnCancelBooking = null!;

        public event Action? DataChanged;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScroll = true;
            BuildUi();
            ApplyRolePermissions();
            RefreshData();
        }

        private void BuildUi()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));

            lstSessions = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F)
            };

            var actionsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(8, 0, 0, 0)
            };

            btnBook = new Button
            {
                Text = "Записаться",
                Size = new Size(190, 36),
                Margin = new Padding(0, 0, 0, 10)
            };
            btnBook.Click += BtnBook_Click;

            btnCancelBooking = new Button
            {
                Text = "Отменить запись",
                Size = new Size(190, 36),
                Margin = new Padding(0, 0, 0, 10)
            };
            btnCancelBooking.Click += BtnCancelBooking_Click;

            actionsPanel.Controls.AddRange([btnBook, btnCancelBooking]);
            layout.Controls.Add(lstSessions, 0, 0);
            layout.Controls.Add(actionsPanel, 1, 0);
            Controls.Add(layout);
        }

        private void ApplyRolePermissions()
        {
            bool isClient = _ctx.Auth.CurrentUser?.Role == UserRole.Client;
            btnBook.Visible = isClient;
            btnCancelBooking.Visible = isClient;
        }

        public void RefreshData()
        {
            if (lstSessions == null) return;

            lstSessions.Items.Clear();
            foreach (TrainingSession s in _ctx.State.Sessions)
            {
                int free = _ctx.Schedule.GetFreeSpots(s);
                lstSessions.Items.Add($"{s.StartTime:dd.MM HH:mm} | {s.Title} ({s.HallName}) — мест: {free}/{s.MaxParticipants}");
            }
        }

        private Client? GetCurrentClient() =>
            _ctx.Auth.CurrentUser is { } user
                ? _ctx.State.Users.OfType<Client>().FirstOrDefault(c => c.Id == user.Id)
                : null;

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (lstSessions.SelectedIndex < 0 || GetCurrentClient() is not { } client) return;

            TrainingSession session = _ctx.State.Sessions[lstSessions.SelectedIndex];
            try
            {
                _ctx.Schedule.BookSession(client, session);
                MessageBox.Show("Вы записаны на тренировку.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancelBooking_Click(object? sender, EventArgs e)
        {
            if (lstSessions.SelectedIndex < 0 || GetCurrentClient() is not { } client) return;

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
                RefreshData();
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