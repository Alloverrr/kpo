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
        private DateTimePicker _dtpReportFrom = null!;
        private DateTimePicker _dtpReportTo = null!;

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
        private CheckBox _chkSessionPersonal = null!;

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
            var pageTrainers = new TabPage("Тренеры");
            var trainersPanel = new TrainersPanel(_ctx) { Dock = DockStyle.Fill };
            trainersPanel.DataChanged += () => { RefreshData(); DataChanged?.Invoke(); };
            pageTrainers.Controls.Add(trainersPanel);

            BuildSummaryPage(pageSummary);
            BuildCatalogPage(pageCatalog);
            BuildSessionsPage(pageSessions);
            BuildClientsPage(pageClients);

            tabs.TabPages.AddRange([pageSummary, pageCatalog, pageSessions, pageClients, pageTrainers]); Controls.Add(tabs);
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
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var filterBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 12)
            };

            var today = DateTime.Today;
            _dtpReportFrom = new DateTimePicker
            {
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(today.Year, today.Month, 1),
                Margin = new Padding(4, 2, 12, 0)
            };

            _dtpReportTo = new DateTimePicker
            {
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = today,
                Margin = new Padding(4, 2, 14, 0)
            };

            var btnRefresh = new Button
            {
                Text = "Сформировать отчёт",
                Size = new Size(185, 30)
            };
            btnRefresh.Click += (_, _) => RefreshData();

            filterBar.Controls.AddRange([
                new Label { Text = "Период с:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) },
        _dtpReportFrom,
        new Label { Text = "по:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) },
        _dtpReportTo,
        btnRefresh
            ]);

            _rtbReport = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10F)
            };

            layout.Controls.Add(filterBar, 0, 0);
            layout.Controls.Add(_rtbReport, 0, 1);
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
            _cmbProdType.SelectedIndexChanged += (_, _) => UpdateProductFieldsState();
            UpdateProductFieldsState();
            var btnAddProduct = new Button
            {
                Text = "Добавить в каталог",
                Size = new Size(200, 34),
                Margin = new Padding(0, 10, 0, 0)
            };
            btnAddProduct.Click += BtnAddProduct_Click;

            var btnUpdateProduct = new Button { Text = "Сохранить изменения", Size = new Size(200, 34) };
            btnUpdateProduct.Click += BtnUpdateProduct_Click;

            var btnDeleteProduct = new Button { Text = "Удалить позицию", Size = new Size(200, 34) };
            btnDeleteProduct.Click += BtnDeleteProduct_Click;

            _lstAdminCatalog.SelectedIndexChanged += (_, _) => FillProductForm();

            form.Controls.AddRange([
             new Label { Text = "Название:", AutoSize = true }, _txtProdName,
             new Label { Text = "Тип:", AutoSize = true }, _cmbProdType,
             new Label { Text = "Цена (руб.):", AutoSize = true }, _numProdPrice,
             new Label { Text = "Остаток (для товаров):", AutoSize = true }, _numProdStock,
             new Label { Text = "Количество занятий (абонемент):", AutoSize = true }, _numProdSessions,
             new Label { Text = "Срок действия (дней):", AutoSize = true }, _numProdDays,
             btnAddProduct, btnUpdateProduct, btnDeleteProduct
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
            _chkSessionPersonal = new CheckBox { Text = "Персональная тренировка", AutoSize = true };
            _chkSessionPersonal.CheckedChanged += (_, _) => _numSessionMax.Enabled = !_chkSessionPersonal.Checked;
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
            var btnUpdateSession = new Button { Text = "Сохранить изменения", Size = new Size(200, 32) };
            btnUpdateSession.Click += BtnUpdateSession_Click;

            _lstAdminSessions.SelectedIndexChanged += (_, _) => FillSessionForm();
            form.Controls.AddRange([
               new Label { Text = "Название:", AutoSize = true }, _txtSessionTitle,
               new Label { Text = "Зал:", AutoSize = true }, _txtSessionHall,
               new Label { Text = "Тренер:", AutoSize = true }, _cmbSessionTrainer,
               new Label { Text = "Дата и время:", AutoSize = true }, _dtpSessionStart,
               new Label { Text = "Макс. участников:", AutoSize = true }, _numSessionMax,
               _chkSessionPersonal,
               btnAddSession,
               btnUpdateSession,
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
            _gridClients.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ShowClientDetails(); };

            var btnDetails = new Button { Text = "Подробнее об абонементах", AutoSize = true, Margin = new Padding(16, 0, 0, 0) };
            btnDetails.Click += (_, _) => ShowClientDetails();
            topBar.Controls.Add(btnDetails);
            layout.Controls.Add(topBar, 0, 0);
            layout.Controls.Add(_gridClients, 0, 1);
            page.Controls.Add(layout);
        }

        public void RefreshData()
        {
            if (_rtbReport == null || _ctx.Auth.CurrentUser?.Role != UserRole.Admin) return;

            try
            {
                DateTime from = _dtpReportFrom.Value.Date;
                DateTime to = _dtpReportTo.Value.Date;

                decimal periodRevenue = _ctx.Report.GetRevenueForPeriod(from, to);
                int periodAttendance = _ctx.Report.GetAttendanceCountForPeriod(from, to);
                var periodOrders = _ctx.Report.GetPaidOrdersForPeriod(from, to);

                decimal totalRevenue = _ctx.Report.GetTotalRevenue();
                int totalAttendance = _ctx.Report.GetTotalAttendanceCount();
                int clientsCount = _ctx.State.Users.OfType<Client>().Count();
                int trainersCount = _ctx.State.Users.OfType<Trainer>().Count();
                int activeMemberships = _ctx.State.Memberships.Count(m => m.IsActive(DateTime.Now));

                string ordersBreakdown = periodOrders.Count == 0
                    ? "  • За выбранный период оплаченных покупок не было."
                    : string.Join(Environment.NewLine, periodOrders.Select(o =>
                        $"  • {o.CreatedAt:dd.MM.yyyy HH:mm} — {o.ProductNameSnapshot} ({o.Quantity} шт.) — {o.TotalAmount:0.00} руб."));

                _rtbReport.Text =
                    $"Отчёт за период с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}:{Environment.NewLine}" +
                    $"  • Выручка за период: {periodRevenue:0.00} руб. (покупок: {periodOrders.Count}){Environment.NewLine}" +
                    $"  • Посещений за период: {periodAttendance}{Environment.NewLine}{Environment.NewLine}" +
                    $"Детализация покупок за период:{Environment.NewLine}" +
                    $"{ordersBreakdown}{Environment.NewLine}{Environment.NewLine}" +
                    $"Общие показатели за всё время:{Environment.NewLine}" +
                    $"  • Общая выручка: {totalRevenue:0.00} руб.{Environment.NewLine}" +
                    $"  • Всего отмеченных посещений: {totalAttendance}{Environment.NewLine}" +
                    $"  • Клиентов в базе: {clientsCount} | Тренеров: {trainersCount} | Активных абонементов: {activeMemberships}";
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(RefreshData), ex);
                MessageBox.Show(ex.Message, "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

                int rowIndex = _gridClients.Rows.Add(
                client.FullName,
                client.Login,
                client.Phone,
                activeMemberships.Count,
                remainingSessions,
                $"{clientBookings.Count} / {attendedCount}");
                _gridClients.Rows[rowIndex].Tag = client;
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

        private Product? GetSelectedProduct() =>
    _lstAdminCatalog.SelectedIndex >= 0
        ? _ctx.State.Catalog[_lstAdminCatalog.SelectedIndex]
        : null;

        private void FillProductForm()
        {
            if (GetSelectedProduct() is not { } p) return;

            _txtProdName.Text = p.Name;
            _cmbProdType.SelectedItem = new ProductTypeItem(p.Type);
            _numProdPrice.Value = p.Price;
            _numProdStock.Value = p.StockQuantity;
            _numProdSessions.Value = p.SessionsCount;
            _numProdDays.Value = p.ValidityDays;
            UpdateProductFieldsState();
        }

        private void BtnUpdateProduct_Click(object? sender, EventArgs e)
        {
            if (GetSelectedProduct() is not { } selected) return;

            var product = new Product
            {
                Id = selected.Id,
                Name = _txtProdName.Text.Trim(),
                Type = ((ProductTypeItem)_cmbProdType.SelectedItem!).Type,
                Price = _numProdPrice.Value,
                StockQuantity = (int)_numProdStock.Value,
                SessionsCount = (int)_numProdSessions.Value,
                ValidityDays = (int)_numProdDays.Value
            };

            try
            {
                _ctx.Shop.AddOrUpdateProduct(product);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnUpdateProduct_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            if (GetSelectedProduct() is not { } product) return;

            var confirm = MessageBox.Show($"Удалить «{product.Name}» из каталога?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _ctx.Shop.DeleteProduct(product);
                _txtProdName.Clear();
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnDeleteProduct_Click), ex);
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
                IsPersonal = _chkSessionPersonal.Checked,
                MaxParticipants = _chkSessionPersonal.Checked ? 1 : (int)_numSessionMax.Value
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

            var session = _ctx.State.Sessions[_lstAdminSessions.SelectedIndex];

            var confirm = MessageBox.Show(
                $"Удалить тренировку «{session.Title}» ({session.StartTime:dd.MM.yyyy HH:mm})? Записи на неё тоже будут удалены.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _ctx.Schedule.DeleteSession(session);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnDeleteSession_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private TrainingSession? GetSelectedAdminSession()
        {
            int i = _lstAdminSessions.SelectedIndex;
            return i >= 0 && i < _ctx.State.Sessions.Count ? _ctx.State.Sessions[i] : null;
        }

        private void FillSessionForm()
        {
            if (GetSelectedAdminSession() is not { } s) return;

            _txtSessionTitle.Text = s.Title;
            _txtSessionHall.Text = s.HallName;
            _chkSessionPersonal.Checked = s.IsPersonal;
            SetValue(_numSessionMax, s.MaxParticipants);
            _dtpSessionStart.Value = s.StartTime;

            var trainerItem = _cmbSessionTrainer.Items.OfType<TrainerItem>()
                .FirstOrDefault(t => t.Id == s.TrainerId);
            if (trainerItem != null)
                _cmbSessionTrainer.SelectedItem = trainerItem;
        }

        private void BtnUpdateSession_Click(object? sender, EventArgs e)
        {
            if (GetSelectedAdminSession() is not { } session)
            {
                MessageBox.Show("Выберите тренировку в списке.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_cmbSessionTrainer.SelectedItem is not TrainerItem trainer)
            {
                MessageBox.Show("Выберите тренера.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _ctx.Schedule.UpdateSession(session.Id, _txtSessionTitle.Text, _txtSessionHall.Text,
                    trainer.Id, _dtpSessionStart.Value, (int)_numSessionMax.Value, _chkSessionPersonal.Checked);

                RefreshData();
                DataChanged?.Invoke();
                MessageBox.Show("Изменения сохранены.", "Расписание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnUpdateSession_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private static void SetValue(NumericUpDown n, decimal value) =>
    n.Value = Math.Clamp(value, n.Minimum, n.Maximum);

        private void UpdateProductFieldsState()
        {
            
            if (_cmbProdType == null || _numProdStock == null ||
                _numProdSessions == null || _numProdDays == null) return;

            if (_cmbProdType.SelectedItem is not ProductTypeItem item) return;

            switch (item.Type)
            {
                case ProductType.Membership:
                    _numProdStock.Enabled = false; SetValue(_numProdStock, 0);
                    _numProdSessions.Enabled = true; if (_numProdSessions.Value == 0) SetValue(_numProdSessions, 8);
                    _numProdDays.Enabled = true; if (_numProdDays.Value == 0) SetValue(_numProdDays, 30);
                    break;

                case ProductType.PersonalTraining:
                    _numProdStock.Enabled = false; SetValue(_numProdStock, 0);
                    _numProdSessions.Enabled = false; SetValue(_numProdSessions, 1);
                    _numProdDays.Enabled = true; if (_numProdDays.Value == 0) SetValue(_numProdDays, 14);
                    break;

                case ProductType.Goods:
                    _numProdStock.Enabled = true;
                    _numProdSessions.Enabled = false; SetValue(_numProdSessions, 0);
                    _numProdDays.Enabled = false; SetValue(_numProdDays, 0);
                    break;
            }
        }
        private void ShowClientDetails()
        {
            if (_gridClients.CurrentRow?.Tag is not Client client)
            {
                MessageBox.Show("Выберите клиента в списке.", "Клиенты",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new Forms.ClientDetailsForm(_ctx, client);
            form.ShowDialog(FindForm());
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