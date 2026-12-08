using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls
{
    public class CabinetControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private Label _lblSummary = null!;
        private Button _btnEditProfile = null!;
        private DataGridView _gridMemberships = null!;
        private DataGridView _gridBookings = null!;
        private DataGridView _gridOrders = null!;
        private Button _btnCancelBooking = null!;

        private System.Collections.Generic.List<Booking> _currentBookings = [];

        public event Action? DataChanged;
        public event Action? LogoutRequested;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScroll = true;
            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(14)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));

            var profileBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            _lblSummary = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(0, 6, 16, 0)
            };

            _btnEditProfile = new Button
            {
                Text = "Редактировать профиль",
                Size = new Size(185, 30)
            };
            _btnEditProfile.Click += BtnEditProfile_Click;

            profileBar.Controls.AddRange([_lblSummary, _btnEditProfile]);

            _gridMemberships = CreateGrid();
            _gridMemberships.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Абонемент / услуга", FillWeight = 35 },
                new DataGridViewTextBoxColumn { HeaderText = "Статус", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Действует до", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Осталось занятий", FillWeight = 25 }
            );

            var bookingsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 8, 0, 8)
            };
            bookingsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bookingsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _gridBookings = CreateGrid();
            _gridBookings.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Тренировка", FillWeight = 35 },
                new DataGridViewTextBoxColumn { HeaderText = "Дата и время", FillWeight = 25 },
                new DataGridViewTextBoxColumn { HeaderText = "Зал", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Статус", FillWeight = 20 }
            );
            _gridBookings.Margin = new Padding(0, 0, 0, 6);

            _btnCancelBooking = new Button
            {
                Text = "Отменить выбранную запись",
                Size = new Size(220, 32)
            };
            _btnCancelBooking.Click += BtnCancelBooking_Click;

            bookingsPanel.Controls.Add(_gridBookings, 0, 0);
            bookingsPanel.Controls.Add(_btnCancelBooking, 0, 1);

            _gridOrders = CreateGrid();
            _gridOrders.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Позиция", FillWeight = 40 },
                new DataGridViewTextBoxColumn { HeaderText = "Кол-во", FillWeight = 15 },
                new DataGridViewTextBoxColumn { HeaderText = "Сумма (руб.)", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Дата покупки", FillWeight = 25 }
            );

            mainLayout.Controls.Add(WrapSection("Профиль", profileBar), 0, 0);
            mainLayout.Controls.Add(WrapSection("Мои абонементы", _gridMemberships), 0, 1);
            mainLayout.Controls.Add(WrapSection("Мои записи на тренировки", bookingsPanel), 0, 2);
            mainLayout.Controls.Add(WrapSection("История покупок", _gridOrders), 0, 3);

            Controls.Add(mainLayout);
        }

        private static Panel WrapSection(string title, Control content)
        {
            var panel = new Panel { Dock = DockStyle.Fill };
            var lbl = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            content.Dock = DockStyle.Fill;
            panel.Controls.Add(content);
            panel.Controls.Add(lbl);
            return panel;
        }

        private static DataGridView CreateGrid() => new()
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

        public void RefreshData()
        {
            if (_gridMemberships == null) return;

            _gridMemberships.Rows.Clear();
            _gridBookings.Rows.Clear();
            _gridOrders.Rows.Clear();
            _currentBookings = [];

            var user = _ctx.Auth.CurrentUser;
            if (user == null)
            {
                _lblSummary.Text = "Пользователь не авторизован.";
                _btnEditProfile.Enabled = false;
                return;
            }

            _btnEditProfile.Enabled = true;
            _lblSummary.Text = $"{user.FullName}  |  Логин: {user.Login}  |  Телефон: {user.Phone}";

            if (user is not Client client)
            {
                _btnCancelBooking.Enabled = false;
                return;
            }

            _btnCancelBooking.Enabled = true;

            var memberships = _ctx.State.Memberships.Where(m => m.ClientId == client.Id).ToList();
            foreach (var m in memberships)
            {
                _gridMemberships.Rows.Add(
                    m.Title,
                    UiFormatter.FormatMembershipStatus(m.GetStatus(DateTime.Now)),
                    m.EndDate.ToString("dd.MM.yyyy"),
                    m.RemainingSessions);
            }

            _currentBookings = _ctx.Schedule.GetClientBookings(client.Id);
            foreach (var b in _currentBookings)
            {
                var session = _ctx.State.Sessions.FirstOrDefault(s => s.Id == b.SessionId);
                string title = session?.Title ?? "Тренировка удалена";
                string dateText = session != null ? session.StartTime.ToString("dd.MM.yyyy HH:mm") : "—";
                string hall = session?.HallName ?? "—";

                _gridBookings.Rows.Add(
                    title,
                    dateText,
                    hall,
                    UiFormatter.FormatBookingStatus(b.Status));
            }

            var orders = _ctx.Shop.GetClientOrders(client.Id);
            foreach (var o in orders)
            {
                decimal total = o.PriceAtPurchase * o.Quantity;
                _gridOrders.Rows.Add(
                    o.ProductNameSnapshot,
                    o.Quantity,
                    $"{total:0.00}",
                    o.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
            }
        }

        private void BtnEditProfile_Click(object? sender, EventArgs e)
        {
            using var form = new Forms.ProfileForm(_ctx);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                RefreshData();
                DataChanged?.Invoke();

                if (form.PasswordChanged)
                    LogoutRequested?.Invoke();
            }
        }

        private void BtnCancelBooking_Click(object? sender, EventArgs e)
        {
            if (_gridBookings.CurrentRow == null) return;
            int idx = _gridBookings.CurrentRow.Index;
            if (idx < 0 || idx >= _currentBookings.Count) return;

            var booking = _currentBookings[idx];

            try
            {
                _ctx.Schedule.CancelBooking(booking);
                MessageBox.Show("Запись отменена, занятие возвращено в абонемент (если он был привязан).",
                    "Отмена записи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnCancelBooking_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка отмены", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}