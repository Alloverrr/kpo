using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly AppContext _ctx;

        private Label lblUserInfo = null!;
        private Button btnSave = null!;
        private Button btnLogout = null!;
        private TabControl tabMain = null!;

        public bool LogoutRequested { get; private set; }

        public MainForm(AppContext ctx)
        {
            _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
            InitializeComponent();
            ConfigureLayout();
            BindUserHeader();
        }

        private void ConfigureLayout()
        {
            Text = "Фитнес-клуб — Панель управления";
            Size = new Size(860, 540);
            MinimumSize = new Size(720, 420);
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
                Location = new Point(625, 10),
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
                Location = new Point(730, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.Click += (_, _) =>
            {
                _ctx.Auth.Logout();
                LogoutRequested = true;
                Close();
            };

            topPanel.Controls.AddRange(new Control[] { lblUserInfo, btnSave, btnLogout });

            tabMain = new TabControl
            {
                Dock = DockStyle.Fill
            };

            Controls.Add(tabMain);
            Controls.Add(topPanel);
        }

        private void BindUserHeader()
        {
            var user = _ctx.Auth.CurrentUser;
            lblUserInfo.Text = user != null
                ? $"{user.FullName}  |  Роль: {user.Role}"
                : "Гость";
        }
    }
}