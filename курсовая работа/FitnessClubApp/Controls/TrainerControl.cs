using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls
{
    public class TrainerControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private DataGridView _gridSessions = null!;
        private DataGridView _gridClients = null!;

        public event Action? DataChanged;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(14)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _gridSessions = CreateGrid("Дата и время", "Тренировка", "Зал", "Записей");
            _gridClients = CreateGrid("Клиент", "Статус");
            _gridSessions.SelectionChanged += (_, _) => RefreshClients();

            var btnAttended = new Button { Text = "Пришёл", Size = new Size(130, 36) };
            btnAttended.Click += (_, _) => SetAttendance(true);

            var btnMissed = new Button { Text = "Не пришёл", Size = new Size(130, 36) };
            btnMissed.Click += (_, _) => SetAttendance(false);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            buttons.Controls.AddRange([btnAttended, btnMissed]);

            layout.Controls.Add(new Label { Text = "Мои занятия", AutoSize = true }, 0, 0);
            layout.Controls.Add(new Label { Text = "Записанные клиенты", AutoSize = true }, 1, 0);
            layout.Controls.Add(_gridSessions, 0, 1);
            layout.Controls.Add(_gridClients, 1, 1);
            layout.Controls.Add(buttons, 1, 2);

            Controls.Add(layout);
        }

        private static DataGridView CreateGrid(params string[] headers)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            foreach (var header in headers)
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = header,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }

            return grid;
        }

        public void RefreshData()
        {
            if (_gridSessions == null) return;
            if (_ctx.Auth.CurrentUser is not { Role: UserRole.Trainer } user) return;

            var selectedId = (_gridSessions.CurrentRow?.Tag as TrainingSession)?.Id;
            _gridSessions.Rows.Clear();

            foreach (var s in _ctx.State.Sessions.Where(s => s.TrainerId == user.Id).OrderBy(s => s.StartTime))
            {
                int index = _gridSessions.Rows.Add(
                    s.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    s.Title,
                    s.HallName,
                    _ctx.Schedule.GetSessionBookings(s.Id).Count);
                _gridSessions.Rows[index].Tag = s;

                if (s.Id == selectedId)
                    _gridSessions.CurrentCell = _gridSessions.Rows[index].Cells[0];
            }

            RefreshClients();
        }

        private void RefreshClients()
        {
            _gridClients.Rows.Clear();
            if (_gridSessions.CurrentRow?.Tag is not TrainingSession session) return;

            foreach (var b in _ctx.Schedule.GetSessionBookings(session.Id))
            {
                var client = _ctx.State.Users.FirstOrDefault(u => u.Id == b.ClientId);
                int index = _gridClients.Rows.Add(
                    client?.FullName ?? "Неизвестный клиент",
                    UiFormatter.FormatBookingStatus(b.Status));
                _gridClients.Rows[index].Tag = b;
            }
        }

        private void SetAttendance(bool attended)
        {
            if (_gridClients.CurrentRow?.Tag is not Booking booking) return;

            try
            {
                _ctx.Attendance.MarkAttendance(booking, attended);
                RefreshClients();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(SetAttendance), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}