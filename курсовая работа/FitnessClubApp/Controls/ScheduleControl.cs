using System;
using System.Collections.Generic;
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

        private DataGridView _gridSessions = null!;
        private Button _btnBook = null!;
        private Button _btnCancelBooking = null!;
        private Label _lblHint = null!;

        private List<TrainingSession> _visibleSessions = [];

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
                Padding = new Padding(14)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));

            _gridSessions = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            };
            _gridSessions.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Дата и время", FillWeight = 22 },
                new DataGridViewTextBoxColumn { HeaderText = "Тренировка", FillWeight = 28 },
                new DataGridViewTextBoxColumn { HeaderText = "Тренер", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Зал", FillWeight = 14 },
                new DataGridViewTextBoxColumn { HeaderText = "Свободно мест", FillWeight = 16 }
            );

            var actionsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 0, 0, 0)
            };

            _btnBook = new Button
            {
                Text = "Записаться",
                Size = new Size(195, 36),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 10)
            };
            _btnBook.Click += BtnBook_Click;

            _btnCancelBooking = new Button
            {
                Text = "Отменить запись",
                Size = new Size(195, 36),
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 0, 0, 14)
            };
            _btnCancelBooking.Click += BtnCancelBooking_Click;

            _lblHint = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(195, 0),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DimGray,
                Text = "Выберите занятие в таблице, чтобы записаться или отменить активную запись."
            };

            actionsPanel.Controls.AddRange([_btnBook, _btnCancelBooking, _lblHint]);

            layout.Controls.Add(_gridSessions, 0, 0);
            layout.Controls.Add(actionsPanel, 1, 0);
            Controls.Add(layout);
        }

        private void ApplyRolePermissions()
        {
            bool isClient = _ctx.Auth.CurrentUser?.Role == UserRole.Client;
            _btnBook.Visible = isClient;
            _btnCancelBooking.Visible = isClient;
            _lblHint.Visible = isClient;
        }

        public void RefreshData()
        {
            if (_gridSessions == null) return;

            _gridSessions.Rows.Clear();
            _visibleSessions = [.. _ctx.State.Sessions.OrderBy(s => s.StartTime)];

            foreach (var session in _visibleSessions)
            {
                int free = _ctx.Schedule.GetFreeSpots(session);
                string trainerName = _ctx.State.Users
                    .FirstOrDefault(u => u.Id == session.TrainerId)?.FullName ?? "Не назначен";

                int rowIndex = _gridSessions.Rows.Add(
                    session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    session.Title,
                    trainerName,
                    session.HallName,
                    $"{free} из {session.MaxParticipants}");

                if (free == 0)
                {
                    _gridSessions.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }

        private Client? GetCurrentClient() =>
            _ctx.Auth.CurrentUser is { } user
                ? _ctx.State.Users.OfType<Client>().FirstOrDefault(c => c.Id == user.Id)
                : null;

        private TrainingSession? GetSelectedSession()
        {
            if (_gridSessions.CurrentRow == null) return null;
            int idx = _gridSessions.CurrentRow.Index;
            return idx >= 0 && idx < _visibleSessions.Count ? _visibleSessions[idx] : null;
        }

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (GetCurrentClient() is not { } client) return;
            if (GetSelectedSession() is not { } session)
            {
                MessageBox.Show("Выберите тренировку в списке.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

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
                _ctx.Logger.Error(nameof(BtnBook_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка записи",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancelBooking_Click(object? sender, EventArgs e)
        {
            if (GetCurrentClient() is not { } client) return;
            if (GetSelectedSession() is not { } session)
            {
                MessageBox.Show("Выберите тренировку в списке.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Booking? booking = _ctx.State.Bookings
                .FirstOrDefault(b => b.ClientId == client.Id
                                  && b.SessionId == session.Id
                                  && b.Status == BookingStatus.Booked);

            if (booking == null)
            {
                MessageBox.Show("Активная запись на это занятие не найдена.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _ctx.Schedule.CancelBooking(booking);
                MessageBox.Show("Запись отменена.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnCancelBooking_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка отмены",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}