using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using FitnessClubApp.Services;

namespace FitnessClubApp.Controls
{
    public class AdminReportControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        // Вкладка 1: Сводка
        private RichTextBox _rtbReport = null!;

        // Вкладка 2: Каталог
        private ListBox _lstAdminCatalog = null!;
        private TextBox _txtProdName = null!;
        private ComboBox _cmbProdType = null!;
        private NumericUpDown _numProdPrice = null!;
        private NumericUpDown _numProdStock = null!;
        private NumericUpDown _numProdSessions = null!;
        private NumericUpDown _numProdDays = null!;

        // Вкладка 3: Расписание
        private ListBox _lstAdminSessions = null!;
        private TextBox _txtSessionTitle = null!;
        private TextBox _txtSessionHall = null!;
        private ComboBox _cmbSessionTrainer = null!;
        private DateTimePicker _dtpSessionStart = null!;
        private NumericUpDown _numSessionMax = null!;

        // Вкладка 4: Клиенты
        private TextBox _txtClientSearch = null!;
        private Label _lblClientsCount = null!;
        private DataGridView _gridClients = null!;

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
            var tabs = new TabControl { Dock = DockStyle.Fill };

            var pageSummary = new TabPage("Сводка");
            var pageCatalog = new TabPage("Каталог магазина");
            var pageSessions = new TabPage("Управление расписанием");
            var pageClients = new TabPage("Клиенты");

            BuildSummaryPage(pageSummary);
            BuildCatalogPage(pageCatalog);
            BuildSessionsPage(pageSessions);
            BuildClientsPage(pageClients);

            tabs.TabPages.AddRange([pageSummary, pageCatalog, pageSessions, pageClients]);
            Controls.Add(tabs);
        }

        private void BuildSummaryPage(TabPage page)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(16)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _rtbReport = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };

            var btnRefresh = new Button
            {
                Text = "Обновить сводку",
                Size = new Size(180, 36)
            };
            btnRefresh.Click += (_, _) => RefreshData();

            layout.Controls.Add(_rtbReport, 0, 0);
            layout.Controls.Add(btnRefresh, 0, 1);
            page.Controls.Add(layout);
        }

        private void BuildCatalogPage(TabPage page)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

            _lstAdminCatalog = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F)
            };

            var form = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 0, 0, 0)
            };

            _txtProdName = new TextBox { Width = 240, PlaceholderText = "Название позиции" };
            _cmbProdType = new ComboBox
            {
                Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbProdType.Items.AddRange([
                new ProductTypeItem(ProductType.Membership),
                new ProductTypeItem(ProductType.PersonalTraining),
                new ProductTypeItem(ProductType.Goods)
            ]);
            _cmbProdType.SelectedIndex = 0;

            _numProdPrice = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 100000, Value = 50, DecimalPlaces = 2 };
            _numProdStock = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 10000, Value = 20 };
            _numProdSessions = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 365, Value = 8 };
            _numProdDays = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 365, Value = 30 };

            var btnAddProduct = new Button
            {
                Text = "Добавить в каталог",
                Size = new Size(200, 34),
                Margin = new Padding(0, 10, 0, 0)
            };
            btnAddProduct.Click += BtnAddProduct_Click;

            form.Controls.AddRange([
                new Label { Text = "Название:", AutoSize = true }, _txtProdName,
                new Label { Text = "Тип:", AutoSize = true }, _cmbProdType,
                new Label { Text = "Цена (руб.):", AutoSize = true }, _numProdPrice,
                new Label { Text = "Остаток (для товаров):", AutoSize = true }, _numProdStock,
                new Label { Text = "Кол-во занятий (абонемент):", AutoSize = true }, _numProdSessions,
                new Label { Text = "Срок действия (дней):", AutoSize = true }, _numProdDays,
                btnAddProduct
            ]);

            layout.Controls.Add(_lstAdminCatalog, 0, 0);
            layout.Controls.Add(form, 1, 0);
            page.Controls.Add(layout);
        }

        private void BuildSessionsPage(TabPage page)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

            _lstAdminSessions = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F)
            };

            var form = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 0, 0, 0)
            };

            _txtSessionTitle = new TextBox { Width = 240, PlaceholderText = "Название тренировки" };
            _txtSessionHall = new TextBox { Width = 240, Text = "Зал №1" };
            _cmbSessionTrainer = new ComboBox { Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            _dtpSessionStart = new DateTimePicker
            {
                Width = 240,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = DateTime.Today.AddDays(1).AddHours(19)
            };
            _numSessionMax = new NumericUpDown { Width = 120, Minimum = 1, Maximum = 100, Value = 12 };

            var btnAddSession = new Button
            {
                Text = "Добавить тренировку",
                Size = new Size(200, 34),
                Margin = new Padding(0, 10, 0, 6)
            };
            btnAddSession.Click += BtnAddSession_Click;

            var btnDeleteSession = new Button
            {
                Text = "Удалить выбранную",
                Size = new Size(200, 32)
            };
            btnDeleteSession.Click += BtnDeleteSession_Click;

            form.Controls.AddRange([
                new Label { Text = "Название:", AutoSize = true }, _txtSessionTitle,
                new Label { Text = "Зал:", AutoSize = true }, _txtSessionHall,
                new Label { Text = "Тренер:", AutoSize = true }, _cmbSessionTrainer,
                new Label { Text = "Дата и время:", AutoSize = true }, _dtpSessionStart,
                new Label { Text = "Макс. участников:", AutoSize = true }, _numSessionMax,
                btnAddSession,
                btnDeleteSession
            ]);

            layout.Controls.Add(_lstAdminSessions, 0, 0);
            layout.Controls.Add(form, 1, 0);
            page.Controls.Add(layout);
        }

        private void BuildClientsPage(TabPage page)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(14)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var topBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            var lblSearch = new Label
            {
                Text = "Поиск клиента:",
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0)
            };

            _txtClientSearch = new TextBox
            {
                Width = 240,
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "ФИО, логин или телефон",
                Margin = new Padding(0, 2, 16, 0)
            };
            _txtClientSearch.TextChanged += (_, _) => RefreshClientsGrid();

            _lblClientsCount = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 5, 0, 0)
            };

            topBar.Controls.AddRange([lblSearch, _txtClientSearch, _lblClientsCount]);

            _gridClients = new DataGridView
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
            _gridClients.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "ФИО", FillWeight = 28 },
                new DataGridViewTextBoxColumn { HeaderText = "Логин", FillWeight = 16 },
                new DataGridViewTextBoxColumn { HeaderText = "Телефон", FillWeight = 18 },
                new DataGridViewTextBoxColumn { HeaderText = "Активных абонементов", FillWeight = 16 },
                new DataGridViewTextBoxColumn { HeaderText = "Остаток занятий", FillWeight = 12 },
                new DataGridViewTextBoxColumn { HeaderText = "Записей / посещений", FillWeight = 14 }
            );

            layout.Controls.Add(topBar, 0, 0);
            layout.Controls.Add(_gridClients, 0, 1);
            page.Controls.Add(layout);
        }

        public void RefreshData()
        {
            if (_rtbReport == null || _ctx.Auth.CurrentUser?.Role != UserRole.Admin) return;

            decimal revenue = _ctx.Report.GetTotalRevenue();
            int attendance = _ctx.Report.GetTotalAttendanceCount();
            int clientsCount = _ctx.State.Users.OfType<Client>().Count();
            int trainersCount = _ctx.State.Users.OfType<Trainer>().Count();
            int activeMemberships = _ctx.State.Memberships.Count(m => m.Status == MembershipStatus.Active);

            _rtbReport.Text =
                $"Финансы и посещаемость:{Environment.NewLine}" +
                $"  • Общая выручка (оплаченные заказы): {revenue} руб.{Environment.NewLine}" +
                $"  • Всего отмеченных посещений: {attendance}{Environment.NewLine}{Environment.NewLine}" +
                $"Статистика клуба:{Environment.NewLine}" +
                $"  • Клиентов в базе: {clientsCount}{Environment.NewLine}" +
                $"  • Тренеров в штате: {trainersCount}{Environment.NewLine}" +
                $"  • Активных абонементов: {activeMemberships}{Environment.NewLine}" +
                $"  • Позиций в каталоге: {_ctx.State.Catalog.Count}{Environment.NewLine}" +
                $"  • Занятий в расписании: {_ctx.State.Sessions.Count}";

            _lstAdminCatalog.Items.Clear();
            foreach (var p in _ctx.State.Catalog)
            {
                _lstAdminCatalog.Items.Add($"{p.Name} [{UiFormatter.FormatProductType(p.Type)}] — {p.Price} руб. (остаток: {p.StockQuantity})");
            }

            _cmbSessionTrainer.Items.Clear();
            foreach (var t in _ctx.State.Users.OfType<Trainer>())
            {
                _cmbSessionTrainer.Items.Add(new TrainerItem(t.Id, t.FullName));
            }
            if (_cmbSessionTrainer.Items.Count > 0 && _cmbSessionTrainer.SelectedIndex < 0)
                _cmbSessionTrainer.SelectedIndex = 0;

            _lstAdminSessions.Items.Clear();
            foreach (var s in _ctx.State.Sessions)
            {
                var tr = _ctx.State.Users.FirstOrDefault(u => u.Id == s.TrainerId);
                string trName = tr?.FullName ?? "Не назначен";
                _lstAdminSessions.Items.Add($"{s.StartTime:dd.MM HH:mm} | {s.Title} ({s.HallName}) — тренер: {trName}");
            }

            RefreshClientsGrid();
        }

        private void RefreshClientsGrid()
        {
            if (_gridClients == null) return;

            _gridClients.Rows.Clear();

            string query = _txtClientSearch?.Text.Trim() ?? string.Empty;
            DateTime now = DateTime.Now;

            var clients = _ctx.State.Users
                .OfType<Client>()
                .OrderBy(c => c.FullName)
                .Where(c => string.IsNullOrEmpty(query)
                    || c.FullName.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || c.Login.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || c.Phone.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var client in clients)
            {
                var activeMemberships = _ctx.State.Memberships
                    .Where(m => m.ClientId == client.Id && m.IsActive(now))
                    .ToList();

                int remainingSessions = activeMemberships.Sum(m => m.RemainingSessions);
                var clientBookings = _ctx.State.Bookings.Where(b => b.ClientId == client.Id).ToList();
                int attendedCount = clientBookings.Count(b => b.Status == BookingStatus.Attended);

                _gridClients.Rows.Add(
                    client.FullName,
                    client.Login,
                    client.Phone,
                    activeMemberships.Count,
                    remainingSessions,
                    $"{clientBookings.Count} / {attendedCount}");
            }

            if (_lblClientsCount != null)
            {
                _lblClientsCount.Text = $"Найдено клиентов: {clients.Count}";
            }
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            string name = _txtProdName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название позиции.", "Каталог", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = new Product
            {
                Name = name,
                Type = ((ProductTypeItem)_cmbProdType.SelectedItem!).Type,
                Price = _numProdPrice.Value,
                StockQuantity = (int)_numProdStock.Value,
                SessionsCount = (int)_numProdSessions.Value,
                ValidityDays = (int)_numProdDays.Value
            };

            try
            {
                _ctx.Shop.AddOrUpdateProduct(product);
                _txtProdName.Clear();
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnAddProduct_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAddSession_Click(object? sender, EventArgs e)
        {
            string title = _txtSessionTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title) || _cmbSessionTrainer.SelectedItem is not TrainerItem trainer)
            {
                MessageBox.Show("Заполните название тренировки и выберите тренера.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var session = new TrainingSession
            {
                TrainerId = trainer.Id,
                Title = title,
                Direction = title,
                HallName = string.IsNullOrWhiteSpace(_txtSessionHall.Text) ? "Зал №1" : _txtSessionHall.Text.Trim(),
                StartTime = _dtpSessionStart.Value,
                DurationMinutes = 60,
                MaxParticipants = (int)_numSessionMax.Value
            };

            try
            {
                _ctx.Schedule.AddSession(session);
                _txtSessionTitle.Clear();
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnAddSession_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteSession_Click(object? sender, EventArgs e)
        {
            if (_lstAdminSessions.SelectedIndex < 0) return;

            try
            {
                var session = _ctx.State.Sessions[_lstAdminSessions.SelectedIndex];
                _ctx.State.Sessions.Remove(session);
                _ctx.State.Bookings.RemoveAll(b => b.SessionId == session.Id);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnDeleteSession_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed record TrainerItem(Guid Id, string Name)
        {
            public override string ToString() => Name;
        }
        private sealed record ProductTypeItem(ProductType Type)
        {
            public override string ToString() => UiFormatter.FormatProductType(Type);
        }
    }
}