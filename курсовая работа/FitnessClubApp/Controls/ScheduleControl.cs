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

        private TextBox _txtSearch = null!;
        private CheckBox _chkShowPast = null!;
        private CheckBox _chkOnlyFree = null!;
        private CheckBox _chkByDate = null!;
        private DateTimePicker _dtpDate = null!;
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
            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(14)
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var filterBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            var lblSearch = new Label
            {
                Text = "Поиск (тренировка / тренер):",
                AutoSize = true,
                Margin = new Padding(0, 6, 6, 0)
            };

            _txtSearch = new TextBox
            {
                Width = 210,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 2, 16, 0)
            };
            _txtSearch.TextChanged += (_, _) => RefreshData();

            _chkOnlyFree = new CheckBox
            {
                Text = "Только со свободными местами",
                AutoSize = true,
                Margin = new Padding(0, 5, 16, 0)
            };
            _chkOnlyFree.CheckedChanged += (_, _) => RefreshData();

            _chkShowPast = new CheckBox
            {
                Text = "Показывать прошедшие",
                AutoSize = true,
                Checked = false,
                Margin = new Padding(0, 5, 0, 0)
            };
            _chkShowPast.CheckedChanged += (_, _) =>
            {
                if (_dtpDate != null)
                    _dtpDate.MinDate = _chkShowPast.Checked
                        ? DateTimePicker.MinimumDateTime
                        : DateTime.Today;
                RefreshData();
            };
            _chkByDate = new CheckBox
            {
                Text = "На дату:",
                AutoSize = true,
                Margin = new Padding(16, 5, 0, 0)
            };

            _dtpDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 110,
                MinDate = DateTime.Today,
                Value = DateTime.Today,
                Enabled = false,
                Margin = new Padding(4, 2, 0, 0)
            };

            _chkByDate.CheckedChanged += (_, _) =>
            {
                _dtpDate.Enabled = _chkByDate.Checked;
                RefreshData();
            };
            _dtpDate.ValueChanged += (_, _) => RefreshData();

            filterBar.Controls.AddRange([lblSearch, _txtSearch, _chkOnlyFree, _chkShowPast, _chkByDate, _dtpDate]);

            var contentLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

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
                new DataGridViewTextBoxColumn { HeaderText = "Дата и время", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Тренировка", FillWeight = 26 },
                new DataGridViewTextBoxColumn { HeaderText = "Тренер", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Зал", FillWeight = 14 },
                new DataGridViewTextBoxColumn { HeaderText = "Места", FillWeight = 20 }
            );
            _gridSessions.SelectionChanged += (_, _) => UpdateActionButtonsState();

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
                Size = new Size(200, 36),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 10)
            };
            _btnBook.Click += BtnBook_Click;

            _btnCancelBooking = new Button
            {
                Text = "Отменить запись",
                Size = new Size(200, 36),
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 0, 0, 14)
            };
            _btnCancelBooking.Click += BtnCancelBooking_Click;

            _lblHint = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(200, 0),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DimGray,
                Text = "Правила списания: занятие списывается при записи. При отмене до начала тренировки оно возвращается на абонемент, при пропуске — сгорает."
            };

            actionsPanel.Controls.AddRange([_btnBook, _btnCancelBooking, _lblHint]);

            contentLayout.Controls.Add(_gridSessions, 0, 0);
            contentLayout.Controls.Add(actionsPanel, 1, 0);

            rootLayout.Controls.Add(filterBar, 0, 0);
            rootLayout.Controls.Add(contentLayout, 0, 1);

            Controls.Add(rootLayout);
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

            string query = _txtSearch?.Text.Trim() ?? string.Empty;
            bool showPast = _chkShowPast?.Checked ?? false;
            bool onlyFree = _chkOnlyFree?.Checked ?? false;
            bool byDate = _chkByDate?.Checked ?? false;
            DateTime selectedDate = _dtpDate?.Value.Date ?? DateTime.Today;
            DateTime now = DateTime.Now;

            IEnumerable<TrainingSession> sessions = _ctx.State.Sessions
                .OrderBy(s => s.StartTime);

            if (!showPast)
            {
                sessions = sessions.Where(s => s.StartTime > now);
            }

            if (byDate)
            {
                sessions = sessions.Where(s => s.StartTime.Date == selectedDate);
            }

            if (onlyFree)
            {
                sessions = sessions.Where(s => _ctx.Schedule.GetFreeSpots(s) > 0);
            }

            if (!string.IsNullOrEmpty(query))
            {
                sessions = sessions.Where(s =>
                {
                    string trainerName = GetTrainerName(s.TrainerId);
                    return s.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                        || trainerName.Contains(query, StringComparison.OrdinalIgnoreCase)
                        || s.HallName.Contains(query, StringComparison.OrdinalIgnoreCase);
                });
            }

            _visibleSessions = [.. sessions];

            foreach (var session in _visibleSessions)
            {
                bool isPast = session.StartTime <= now;
                int free = _ctx.Schedule.GetFreeSpots(session);
                string trainerName = GetTrainerName(session.TrainerId);
                string spotsText = isPast
                    ? "Завершено"
                    : $"Свободно {free} из {session.MaxParticipants}";

                int rowIndex = _gridSessions.Rows.Add(
                    session.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    session.IsPersonal ? $"{session.Title} (персональная)" : session.Title,
                    trainerName,
                    session.HallName,
                    spotsText);
                _gridSessions.Rows[rowIndex].Tag = session;
                if (isPast || free == 0)
                {
                    _gridSessions.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }

            UpdateActionButtonsState();
        }

        private void UpdateActionButtonsState()
        {
            if (_btnBook == null || _btnCancelBooking == null) return;

            var session = GetSelectedSession();
            if (session == null)
            {
                _btnBook.Enabled = false;
                _btnCancelBooking.Enabled = false;
                return;
            }

            bool isPast = session.StartTime <= DateTime.Now;
            int free = _ctx.Schedule.GetFreeSpots(session);

            _btnBook.Enabled = !isPast && free > 0;
            _btnCancelBooking.Enabled = !isPast;
        }

        private string GetTrainerName(Guid trainerId) =>
            _ctx.State.Users.FirstOrDefault(u => u.Id == trainerId)?.FullName ?? "Не назначен";

        private Client? GetCurrentClient() =>
            _ctx.Auth.CurrentUser is { } user
                ? _ctx.State.Users.OfType<Client>().FirstOrDefault(c => c.Id == user.Id)
                : null;

        private TrainingSession? GetSelectedSession() =>
               _gridSessions.CurrentRow?.Tag as TrainingSession;

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (GetCurrentClient() is not { } client) return;
            if (GetSelectedSession() is not { } session) return;

            if (session.StartTime <= DateTime.Now)
            {
                MessageBox.Show("Нельзя записаться на уже прошедшую тренировку.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _ctx.Schedule.BookSession(client, session);
                MessageBox.Show("Вы записаны на тренировку. Занятие списано с активного абонемента.", "Расписание",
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
            if (GetSelectedSession() is not { } session) return;

            if (session.StartTime <= DateTime.Now)
            {
                MessageBox.Show("Нельзя отменить уже прошедшую тренировку.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Запись отменена, занятие возвращено на абонемент.", "Расписание",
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