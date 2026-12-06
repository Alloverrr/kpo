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

        private Label lblUserInfo = null!;
        private Button btnSave = null!;
        private Button btnLogout = null!;
        private TabControl tabMain = null!;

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

            lblUserInfo = new Label
            {
                AutoSize = true,
                Location = new Point(12, 14),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            btnSave = new Button
            {
                Text = "Сохранить",
                Size = new Size(95, 28),
                Location = new Point(645, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnSave.Click += (_, _) =>
            {
                _ctx.SaveAll();
                MessageBox.Show("Данные сохранены.", "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnLogout = new Button
            {
                Text = "Выйти",
                Size = new Size(95, 28),
                Location = new Point(750, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.Click += (_, _) =>
            {
                _ctx.Auth.Logout();
                LogoutRequested = true;
                Close();
            };

            topPanel.Controls.AddRange([lblUserInfo, btnSave, btnLogout]);

            tabMain = new TabControl { Dock = DockStyle.Fill };
            tabMain.SelectedIndexChanged += (_, _) => RefreshActiveTab();
            Controls.AddRange([tabMain, topPanel]);
        }

        private void CreateControls()
        {
            _scheduleControl = new ScheduleControl(_ctx) { Dock = DockStyle.Fill };
            _shopControl = new ShopControl(_ctx) { Dock = DockStyle.Fill };
            _cabinetControl = new CabinetControl(_ctx) { Dock = DockStyle.Fill };
            _trainerControl = new TrainerControl(_ctx) { Dock = DockStyle.Fill };
            _adminReportControl = new AdminReportControl(_ctx) { Dock = DockStyle.Fill };

            _scheduleControl.DataChanged += () => _cabinetControl.RefreshData();
            _shopControl.DataChanged += () => _cabinetControl.RefreshData();
            _trainerControl.DataChanged += () => _adminReportControl.RefreshData();
        }

        private void ApplyRoleTabs()
        {
            tabMain.TabPages.Clear();

            var user = _ctx.Auth.CurrentUser;
            if (user != null)
            {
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
        }
        private void RefreshActiveTab()
        {
            if (tabMain.SelectedTab?.Controls.Count > 0)
            {
                switch (tabMain.SelectedTab.Controls[0])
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
            tabMain.TabPages.Add(page);
        }

        private void BindUserHeader()
        {
            var user = _ctx.Auth.CurrentUser;
            lblUserInfo.Text = user != null
                ? $"{user.FullName}  |  Роль: {UiFormatter.FormatUserRole(user.Role)}"
                : "Гость";
        }
    }
}