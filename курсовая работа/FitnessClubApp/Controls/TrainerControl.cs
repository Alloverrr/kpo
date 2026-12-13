using System;
using System.Collections.Generic;
using System.ComponentModel;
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

        private TextBox _txtSessionSearch = null!;
        private ComboBox _cmbPeriod = null!;
        private CheckBox _chkByDate = null!;
        private DateTimePicker _dtpFrom = null!;
        private DateTimePicker _dtpTo = null!;
        private DataGridView _gridSessions = null!;

        private Label _lblSessionInfo = null!;
        private TextBox _txtClientSearch = null!;
        private ComboBox _cmbStatus = null!;
        private DataGridView _gridBookings = null!;
        private Button _btnAttended = null!;
        private Button _btnMissed = null!;
        private Button _btnAllAttended = null!;

        private bool _loading;

        public event Action? DataChanged;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScroll = true;
            BuildUi();
            RefreshData();
        }


        private static DataGridView CreateGrid(bool multiSelect, params DataGridViewColumn[] columns)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = multiSelect,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            };
            grid.Columns.AddRange(columns);
            return grid;
        }

        private static Label CreateTitle(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 6)
        };

        private static FlowLayoutPanel CreateBar() => new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 6)
        };

        private void BuildUi()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));

            root.Controls.Add(BuildSessionsPanel(), 0, 0);
            root.Controls.Add(BuildBookingsPanel(), 1, 0);
            Controls.Add(root);
        }

        private TableLayoutPanel BuildSessionsPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(0, 0, 8, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var bar = CreateBar();

            _txtSessionSearch = new TextBox
            {
                Width = 150,
                PlaceholderText = "Название или зал",
                Margin = new Padding(0, 2, 10, 0)
            };
            _txtSessionSearch.TextChanged += (_, _) => RefreshSessions();

            _cmbPeriod = new ComboBox
            {
                Width = 125,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 10, 0)
            };
            _cmbPeriod.Items.AddRange(["Все занятия", "Предстоящие", "Прошедшие"]);
            _cmbPeriod.SelectedIndex = 0;
            _cmbPeriod.SelectedIndexChanged += (_, _) => RefreshSessions();

            _chkByDate = new CheckBox
            {
                Text = "Даты:",
                AutoSize = true,
                Margin = new Padding(0, 5, 4, 0)
            };

            _dtpFrom = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 105,
                Value = DateTime.Today.AddDays(-7),
                Enabled = false,
                Margin = new Padding(0, 2, 4, 0)
            };
            _dtpTo = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 105,
                Value = DateTime.Today.AddDays(30),
                Enabled = false,
                Margin = new Padding(0, 2, 0, 0)
            };
            _chkByDate.CheckedChanged += (_, _) =>
            {
                _dtpFrom.Enabled = _dtpTo.Enabled = _chkByDate.Checked;
                RefreshSessions();
            };
            _dtpFrom.ValueChanged += (_, _) => RefreshSessions();
            _dtpTo.ValueChanged += (_, _) => RefreshSessions();

            bar.Controls.AddRange([_txtSessionSearch, _cmbPeriod, _chkByDate, _dtpFrom, _dtpTo]);

            _gridSessions = CreateGrid(false,
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Дата и время",
                    FillWeight = 26,
                    DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
                },
                new DataGridViewTextBoxColumn { HeaderText = "Занятие", FillWeight = 30 },
                new DataGridViewTextBoxColumn { HeaderText = "Зал", FillWeight = 14 },
                new DataGridViewTextBoxColumn { HeaderText = "Записей", FillWeight = 12 },
                new DataGridViewTextBoxColumn { HeaderText = "Статус", FillWeight = 18 });
            _gridSessions.SelectionChanged += (_, _) =>
            {
                if (!_loading) RefreshBookings();
            };

            panel.Controls.Add(CreateTitle("Мои занятия"), 0, 0);
            panel.Controls.Add(bar, 0, 1);
            panel.Controls.Add(_gridSessions, 0, 2);
            return panel;
        }

        private TableLayoutPanel BuildBookingsPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(8, 0, 0, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _lblSessionInfo = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(520, 0),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 6),
                Text = "Выберите занятие слева"
            };

            var bar = CreateBar();

            _txtClientSearch = new TextBox
            {
                Width = 150,
                PlaceholderText = "Поиск по имени",
                Margin = new Padding(0, 2, 10, 0)
            };
            _txtClientSearch.TextChanged += (_, _) => RefreshBookings();

            _cmbStatus = new ComboBox
            {
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 0, 0)
            };
            _cmbStatus.Items.AddRange([
                new StatusFilter("Все статусы", null),
                new StatusFilter(UiFormatter.FormatBookingStatus(BookingStatus.Booked), BookingStatus.Booked),
                new StatusFilter(UiFormatter.FormatBookingStatus(BookingStatus.Attended), BookingStatus.Attended),
                new StatusFilter(UiFormatter.FormatBookingStatus(BookingStatus.Missed), BookingStatus.Missed)
            ]);
            _cmbStatus.SelectedIndex = 0;
            _cmbStatus.SelectedIndexChanged += (_, _) => RefreshBookings();

            bar.Controls.AddRange([_txtClientSearch, _cmbStatus]);

            _gridBookings = CreateGrid(true,
                new DataGridViewTextBoxColumn { HeaderText = "Клиент", FillWeight = 45 },
                new DataGridViewTextBoxColumn { HeaderText = "Телефон", FillWeight = 30 },
                new DataGridViewTextBoxColumn { HeaderText = "Статус", FillWeight = 25 });

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 8, 0, 0)
            };

            _btnAttended = new Button { Text = "Пришёл (выбранные)", Size = new Size(170, 34) };
            _btnMissed = new Button { Text = "Не пришёл (выбранные)", Size = new Size(185, 34) };
            _btnAllAttended = new Button { Text = "Пришли все", Size = new Size(130, 34) };
            _btnAttended.Click += (_, _) => MarkSelected(true);
            _btnMissed.Click += (_, _) => MarkSelected(false);
            _btnAllAttended.Click += (_, _) => MarkAllAttended();

            var hint = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(520, 0),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5F),
                Text = "Несколько клиентов: Ctrl+клик или Shift+клик. " +
                       "Отмечать посещаемость можно после начала занятия."
            };

            buttons.Controls.AddRange([_btnAttended, _btnMissed, _btnAllAttended, hint]);

            panel.Controls.Add(_lblSessionInfo, 0, 0);
            panel.Controls.Add(bar, 0, 1);
            panel.Controls.Add(_gridBookings, 0, 2);
            panel.Controls.Add(buttons, 0, 3);
            return panel;
        }


        public void RefreshData()
        {
            if (_gridSessions == null) return;
            RefreshSessions();
        }

        private static void ReapplySort(DataGridView grid, DataGridViewColumn? column, SortOrder order)
        {
            if (column == null || order == SortOrder.None) return;
            grid.Sort(column, order == SortOrder.Ascending
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending);
        }

        private void RefreshSessions()
        {
            if (_gridSessions == null) return;

            var sortColumn = _gridSessions.SortedColumn;
            var sortOrder = _gridSessions.SortOrder;
            Guid? keepId = (_gridSessions.CurrentRow?.Tag as TrainingSession)?.Id;

            _loading = true;
            _gridSessions.Rows.Clear();

            if (_ctx.Auth.CurrentUser is { Role: UserRole.Trainer } user)
            {
                DateTime now = DateTime.Now;
                string query = _txtSessionSearch.Text.Trim();

                IEnumerable<TrainingSession> sessions =
                    _ctx.State.Sessions.Where(s => s.TrainerId == user.Id);

                if (_cmbPeriod.SelectedIndex == 1)
                    sessions = sessions.Where(s => s.StartTime > now);
                else if (_cmbPeriod.SelectedIndex == 2)
                    sessions = sessions.Where(s => s.StartTime <= now);

                if (_chkByDate.Checked)
                {
                    DateTime from = _dtpFrom.Value.Date;
                    DateTime to = _dtpTo.Value.Date;
                    sessions = sessions.Where(s => s.StartTime.Date >= from && s.StartTime.Date <= to);
                }

                if (query.Length > 0)
                {
                    sessions = sessions.Where(s =>
                        s.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        s.HallName.Contains(query, StringComparison.OrdinalIgnoreCase));
                }

                foreach (var s in sessions.OrderBy(s => s.StartTime))
                {
                    int count = _ctx.Schedule.GetSessionBookings(s.Id).Count;
                    string status = s.StartTime > now ? "Предстоит"
                        : s.StartTime.AddMinutes(s.DurationMinutes) > now ? "Идёт"
                        : "Завершено";

                    int i = _gridSessions.Rows.Add(
                        s.StartTime,
                        s.IsPersonal ? $"{s.Title} (персональная)" : s.Title,
                        s.HallName,
                        count,
                        status);
                    _gridSessions.Rows[i].Tag = s;
                }
            }

            ReapplySort(_gridSessions, sortColumn, sortOrder);

            
            DataGridViewRow? target = _gridSessions.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => (r.Tag as TrainingSession)?.Id == keepId)
                ?? (_gridSessions.Rows.Count > 0 ? _gridSessions.Rows[0] : null);

            _gridSessions.ClearSelection();
            if (target != null)
            {
                _gridSessions.CurrentCell = target.Cells[0];
                target.Selected = true;
            }
            else
            {
                _gridSessions.CurrentCell = null;
            }

            _loading = false;
            RefreshBookings();
        }

        private TrainingSession? GetSelectedSession() =>
            _gridSessions.CurrentRow?.Tag as TrainingSession;

        private void RefreshBookings()
        {
            if (_gridBookings == null) return;

            var sortColumn = _gridBookings.SortedColumn;
            var sortOrder = _gridBookings.SortOrder;
            _gridBookings.Rows.Clear();

            var session = GetSelectedSession();
            if (session == null)
            {
                _lblSessionInfo.Text = "Выберите занятие слева";
                UpdateButtons(null);
                return;
            }

            string query = _txtClientSearch.Text.Trim();
            BookingStatus? statusFilter = (_cmbStatus.SelectedItem as StatusFilter)?.Status;

            var allBookings = _ctx.Schedule.GetSessionBookings(session.Id);   // без отменённых
            foreach (var b in allBookings)
            {
                var client = _ctx.State.Users.FirstOrDefault(u => u.Id == b.ClientId);
                string name = client?.FullName ?? "Неизвестный клиент";

                if (statusFilter != null && b.Status != statusFilter) continue;
                if (query.Length > 0 && !name.Contains(query, StringComparison.OrdinalIgnoreCase)) continue;

                int i = _gridBookings.Rows.Add(
                    name,
                    client?.Phone ?? "—",
                    UiFormatter.FormatBookingStatus(b.Status));
                _gridBookings.Rows[i].Tag = b;
            }

            if (sortColumn != null)
                ReapplySort(_gridBookings, sortColumn, sortOrder);
            else if (_gridBookings.Rows.Count > 0)
                _gridBookings.Sort(_gridBookings.Columns[0], ListSortDirection.Ascending);

            _gridBookings.ClearSelection();

            _lblSessionInfo.Text =
                $"{session.Title}, {session.StartTime:dd.MM.yyyy HH:mm}, {session.HallName}" +
                $"{Environment.NewLine}Записано клиентов: {allBookings.Count}, показано: {_gridBookings.Rows.Count}";

            UpdateButtons(session);
        }

        private void UpdateButtons(TrainingSession? session)
        {
            bool canMark = session != null
                           && session.StartTime <= DateTime.Now
                           && _gridBookings.Rows.Count > 0;
            _btnAttended.Enabled = canMark;
            _btnMissed.Enabled = canMark;
            _btnAllAttended.Enabled = canMark;
        }


        private void MarkSelected(bool attended)
        {
            var bookings = _gridBookings.SelectedRows
                .Cast<DataGridViewRow>()
                .Select(r => r.Tag as Booking)
                .OfType<Booking>()
                .ToList();

            if (bookings.Count == 0)
            {
                MessageBox.Show("Выберите одного или нескольких клиентов (Ctrl+клик или Shift+клик).",
                    "Тренерская", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Mark(bookings, attended);
        }

        private void MarkAllAttended()
        {
            var bookings = _gridBookings.Rows
                .Cast<DataGridViewRow>()
                .Select(r => r.Tag as Booking)
                .OfType<Booking>()
                .Where(b => b.Status == BookingStatus.Booked)
                .ToList();

            if (bookings.Count == 0)
            {
                MessageBox.Show("Нет клиентов, у которых посещаемость ещё не отмечена.",
                    "Тренерская", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Отметить «пришёл» у {bookings.Count} клиентов, у которых отметки ещё нет?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            Mark(bookings, true);
        }

        private void Mark(List<Booking> bookings, bool attended)
        {
            try
            {
                var (marked, errors) = _ctx.Attendance.MarkAttendanceBulk(bookings, attended);

                RefreshSessions();
                DataChanged?.Invoke();

                if (errors.Count > 0)
                {
                    MessageBox.Show(
                        $"Отмечено: {marked}. Не удалось: {bookings.Count - marked}." +
                        $"{Environment.NewLine}{string.Join(Environment.NewLine, errors)}",
                        "Тренерская", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(Mark), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed record StatusFilter(string Name, BookingStatus? Status)
        {
            public override string ToString() => Name;
        }
    }
}