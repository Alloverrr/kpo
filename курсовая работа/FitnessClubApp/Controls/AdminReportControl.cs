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
        private RichTextBox rtbReport = null!;

        // Вкладка 2: Каталог
        private ListBox lstAdminCatalog = null!;
        private TextBox txtProdName = null!;
        private ComboBox cmbProdType = null!;
        private NumericUpDown numProdPrice = null!;
        private NumericUpDown numProdStock = null!;
        private NumericUpDown numProdSessions = null!;
        private NumericUpDown numProdDays = null!;

        // Вкладка 3: Расписание
        private ListBox lstAdminSessions = null!;
        private TextBox txtSessionTitle = null!;
        private TextBox txtSessionHall = null!;
        private ComboBox cmbSessionTrainer = null!;
        private DateTimePicker dtpSessionStart = null!;
        private NumericUpDown numSessionMax = null!;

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

            BuildSummaryPage(pageSummary);
            BuildCatalogPage(pageCatalog);
            BuildSessionsPage(pageSessions);

            tabs.TabPages.AddRange([pageSummary, pageCatalog, pageSessions]);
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

            rtbReport = new RichTextBox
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

            layout.Controls.Add(rtbReport, 0, 0);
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

            lstAdminCatalog = new ListBox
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

            txtProdName = new TextBox { Width = 240, PlaceholderText = "Название позиции" };
            cmbProdType = new ComboBox
            {
                Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProdType.Items.AddRange([
                new ProductTypeItem(ProductType.Membership),
                new ProductTypeItem(ProductType.PersonalTraining),
                new ProductTypeItem(ProductType.Goods)
            ]);
            cmbProdType.SelectedIndex = 0;

            numProdPrice = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 100000, Value = 50, DecimalPlaces = 2 };
            numProdStock = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 10000, Value = 20 };
            numProdSessions = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 365, Value = 8 };
            numProdDays = new NumericUpDown { Width = 140, Minimum = 0, Maximum = 365, Value = 30 };

            var btnAddProduct = new Button
            {
                Text = "Добавить в каталог",
                Size = new Size(200, 34),
                Margin = new Padding(0, 10, 0, 0)
            };
            btnAddProduct.Click += BtnAddProduct_Click;

            form.Controls.AddRange([
                new Label { Text = "Название:", AutoSize = true }, txtProdName,
                new Label { Text = "Тип:", AutoSize = true }, cmbProdType,
                new Label { Text = "Цена (руб.):", AutoSize = true }, numProdPrice,
                new Label { Text = "Остаток (для товаров):", AutoSize = true }, numProdStock,
                new Label { Text = "Кол-во занятий (абонемент):", AutoSize = true }, numProdSessions,
                new Label { Text = "Срок действия (дней):", AutoSize = true }, numProdDays,
                btnAddProduct
            ]);

            layout.Controls.Add(lstAdminCatalog, 0, 0);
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

            lstAdminSessions = new ListBox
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

            txtSessionTitle = new TextBox { Width = 240, PlaceholderText = "Название тренировки" };
            txtSessionHall = new TextBox { Width = 240, Text = "Зал №1" };
            cmbSessionTrainer = new ComboBox { Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            dtpSessionStart = new DateTimePicker
            {
                Width = 240,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = DateTime.Today.AddDays(1).AddHours(19)
            };
            numSessionMax = new NumericUpDown { Width = 120, Minimum = 1, Maximum = 100, Value = 12 };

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
                new Label { Text = "Название:", AutoSize = true }, txtSessionTitle,
                new Label { Text = "Зал:", AutoSize = true }, txtSessionHall,
                new Label { Text = "Тренер:", AutoSize = true }, cmbSessionTrainer,
                new Label { Text = "Дата и время:", AutoSize = true }, dtpSessionStart,
                new Label { Text = "Макс. участников:", AutoSize = true }, numSessionMax,
                btnAddSession,
                btnDeleteSession
            ]);

            layout.Controls.Add(lstAdminSessions, 0, 0);
            layout.Controls.Add(form, 1, 0);
            page.Controls.Add(layout);
        }

        public void RefreshData()
        {
            if (rtbReport == null || _ctx.Auth.CurrentUser?.Role != UserRole.Admin) return;

            decimal revenue = _ctx.Report.GetTotalRevenue();
            int attendance = _ctx.Report.GetTotalAttendanceCount();
            int clientsCount = _ctx.State.Users.OfType<Client>().Count();
            int trainersCount = _ctx.State.Users.OfType<Trainer>().Count();
            int activeMemberships = _ctx.State.Memberships.Count(m => m.Status == MembershipStatus.Active);

            rtbReport.Text =
                $"Финансы и посещаемость:{Environment.NewLine}" +
                $"  • Общая выручка (оплаченные заказы): {revenue} руб.{Environment.NewLine}" +
                $"  • Всего отмеченных посещений: {attendance}{Environment.NewLine}{Environment.NewLine}" +
                $"Статистика клуба:{Environment.NewLine}" +
                $"  • Клиентов в базе: {clientsCount}{Environment.NewLine}" +
                $"  • Тренеров в штате: {trainersCount}{Environment.NewLine}" +
                $"  • Активных абонементов: {activeMemberships}{Environment.NewLine}" +
                $"  • Позиций в каталоге: {_ctx.State.Catalog.Count}{Environment.NewLine}" +
                $"  • Занятий в расписании: {_ctx.State.Sessions.Count}";

            lstAdminCatalog.Items.Clear();
            foreach (var p in _ctx.State.Catalog)
            {
                lstAdminCatalog.Items.Add($"{p.Name} [{UiFormatter.FormatProductType(p.Type)}] — {p.Price} руб. (остаток: {p.StockQuantity})");
            }

            cmbSessionTrainer.Items.Clear();
            foreach (var t in _ctx.State.Users.OfType<Trainer>())
            {
                cmbSessionTrainer.Items.Add(new TrainerItem(t.Id, t.FullName));
            }
            if (cmbSessionTrainer.Items.Count > 0 && cmbSessionTrainer.SelectedIndex < 0)
                cmbSessionTrainer.SelectedIndex = 0;

            lstAdminSessions.Items.Clear();
            foreach (var s in _ctx.State.Sessions)
            {
                var tr = _ctx.State.Users.FirstOrDefault(u => u.Id == s.TrainerId);
                string trName = tr?.FullName ?? "Не назначен";
                lstAdminSessions.Items.Add($"{s.StartTime:dd.MM HH:mm} | {s.Title} ({s.HallName}) — тренер: {trName}");
            }
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            string name = txtProdName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название позиции.", "Каталог", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = new Product
            {
                Name = name,
                Type = ((ProductTypeItem)cmbProdType.SelectedItem!).Type,
                Price = numProdPrice.Value,
                StockQuantity = (int)numProdStock.Value,
                SessionsCount = (int)numProdSessions.Value,
                ValidityDays = (int)numProdDays.Value
            };

            try
            {
                _ctx.Shop.AddOrUpdateProduct(product);
                txtProdName.Clear();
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
            string title = txtSessionTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title) || cmbSessionTrainer.SelectedItem is not TrainerItem trainer)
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
                HallName = string.IsNullOrWhiteSpace(txtSessionHall.Text) ? "Зал №1" : txtSessionHall.Text.Trim(),
                StartTime = dtpSessionStart.Value,
                DurationMinutes = 60,
                MaxParticipants = (int)numSessionMax.Value
            };

            try
            {
                _ctx.Schedule.AddSession(session);
                txtSessionTitle.Clear();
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
            if (lstAdminSessions.SelectedIndex < 0) return;

            try
            {
                var session = _ctx.State.Sessions[lstAdminSessions.SelectedIndex];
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