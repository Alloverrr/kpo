using System;
using System.Drawing;
using System.Windows.Forms;
using FitnessClubApp.Controls;
using FitnessClubApp.Enums;

namespace FitnessClubApp.Forms
{
    public partial class MainForm(AppContext ctx) : Form
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private Label _lblUserInfo = null!;
        private Button _btnSave = null!;
        private Button _btnLogout = null!;
        private TabControl _tabMain = null!;

        private ScheduleControl _scheduleControl = null!;
        private ShopControl _shopControl = null!;
        private CabinetControl _cabinetControl = null!;
        private TrainerControl _trainerControl = null!;
        private AdminReportControl _adminReportControl = null!;

        public bool LogoutRequested { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ConfigureLayout();
            CreateControls();
            ApplyRoleTabs();
            BindUserHeader();
            Theme.Apply(this);
        }

        private void ConfigureLayout()
        {
            Text = "Фитнес-клуб — Панель управления";
            Size = new Size(880, 560);
            MinimumSize = new Size(740, 440);
            StartPosition = FormStartPosition.CenterScreen;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(12, 8, 12, 8)
            };

            _lblUserInfo = new Label
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var rightButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true
            };

            _btnLogout = new Button
            {
                Text = "Выйти",
                Size = new Size(95, 30),
                Margin = new Padding(8, 0, 0, 0)
            };
            _btnLogout.Click += BtnLogout_Click;

            _btnSave = new Button
            {
                Text = "Сохранить",
                Size = new Size(95, 30),
                Margin = new Padding(0)
            };
            _btnSave.Click += BtnSave_Click;

            rightButtons.Controls.AddRange([_btnLogout, _btnSave]);
            topPanel.Controls.AddRange([_lblUserInfo, rightButtons]);

            _tabMain = new TabControl { Dock = DockStyle.Fill };
            _tabMain.SelectedIndexChanged += (_, _) => RefreshActiveTab();

            Controls.Add(_tabMain);
            Controls.Add(topPanel);
        }

        private void CreateControls()
        {
            _scheduleControl = new ScheduleControl(_ctx) { Dock = DockStyle.Fill };
            _shopControl = new ShopControl(_ctx) { Dock = DockStyle.Fill };
            _cabinetControl = new CabinetControl(_ctx) { Dock = DockStyle.Fill };
            _trainerControl = new TrainerControl(_ctx) { Dock = DockStyle.Fill };
            _adminReportControl = new AdminReportControl(_ctx) { Dock = DockStyle.Fill };

            _scheduleControl.DataChanged += () => _cabinetControl.RefreshData();
            _shopControl.DataChanged += () =>
            {
                _cabinetControl.RefreshData();
                _scheduleControl.RefreshData();
            };
            _cabinetControl.DataChanged += () =>
            {
                _scheduleControl.RefreshData();
                BindUserHeader();
            };
            _cabinetControl.LogoutRequested += () =>
            {
                LogoutRequested = true;
                Close();
            };
            _trainerControl.DataChanged += () =>
            {
                _adminReportControl.RefreshData();
                _scheduleControl.RefreshData();
            };
        }

        private void ApplyRoleTabs()
        {
            _tabMain.TabPages.Clear();

            var user = _ctx.Auth.CurrentUser;
            if (user == null) return;

            AddTab("Расписание", _scheduleControl);

            switch (user.Role)
            {
                case UserRole.Client:
                    AddTab("Магазин", _shopControl);
                    AddTab("Личный кабинет", _cabinetControl);
                    break;
                case UserRole.Trainer:
                    AddTab("Тренерская", _trainerControl);
                    break;
                case UserRole.Admin:
                    AddTab("Администрирование", _adminReportControl);
                    break;
            }
        }

        private void RefreshActiveTab()
        {
            if (_tabMain.SelectedTab?.Controls.Count > 0)
            {
                switch (_tabMain.SelectedTab.Controls[0])
                {
                    case ScheduleControl s: s.RefreshData(); break;
                    case ShopControl sh: sh.RefreshData(); break;
                    case CabinetControl c: c.RefreshData(); break;
                    case TrainerControl t: t.RefreshData(); break;
                    case AdminReportControl a: a.RefreshData(); break;
                }
            }
        }

        private void AddTab(string title, Control content)
        {
            var page = new TabPage(title);
            page.Controls.Add(content);
            _tabMain.TabPages.Add(page);
        }

        private void BindUserHeader()
        {
            var user = _ctx.Auth.CurrentUser;
            _lblUserInfo.Text = user != null
                ? $"{user.FullName}  |  Роль: {UiFormatter.FormatUserRole(user.Role)}"
                : "Гость";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                _ctx.SaveAll();
                MessageBox.Show("Данные сохранены.", "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnSave_Click), ex);
                MessageBox.Show($"Не удалось сохранить данные: {ex.Message}", "Ошибка сохранения",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            _ctx.Auth.Logout();
            LogoutRequested = true;
            Close();
        }
    }
}