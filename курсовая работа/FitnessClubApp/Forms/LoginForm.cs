using FitnessClubApp.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AppContext _ctx;

        private TextBox txtLogin = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Label lblError = null!;
        private Button btnLogin = null!;

        public LoginForm(AppContext ctx)
        {
            _ctx = ctx;
            InitializeComponent();
            BuildUi();

            if (!string.IsNullOrWhiteSpace(_ctx.Settings.LastLogin))
            {
                txtLogin.Text = _ctx.Settings.LastLogin;
            }
        }

        private void BuildUi()
        {
            Text = "Фитнес-клуб — Вход";
            Size = new Size(400, 290);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblTitle = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 18)
            };

            var lblLogin = new Label
            {
                Text = "Логин:",
                Location = new Point(28, 60),
                AutoSize = true
            };

            txtLogin = new TextBox
            {
                Location = new Point(28, 82),
                Width = 330
            };

            var lblPass = new Label
            {
                Text = "Пароль:",
                Location = new Point(28, 118),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(28, 140),
                Width = 330,
                UseSystemPasswordChar = true
            };

            chkShowPassword = new CheckBox
            {
                Text = "Показать пароль",
                Location = new Point(28, 168),
                AutoSize = true
            };
            chkShowPassword.CheckedChanged += (_, _) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            lblError = new Label
            {
                ForeColor = Color.Firebrick,
                Location = new Point(28, 194),
                Size = new Size(330, 20)
            };

            btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(28, 218),
                Size = new Size(330, 30)
            };
            btnLogin.Click += BtnLogin_Click;

            AcceptButton = btnLogin;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblLogin, txtLogin,
                lblPass, txtPassword, chkShowPassword,
                lblError, btnLogin
            });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль.";
                return;
            }

            var user = _ctx.Auth.Login(login, password);
            if (user == null)
            {
                lblError.Text = "Неверный логин или пароль.";
                return;
            }

            _ctx.Settings.LastLogin = login;
            _ctx.Settings.Save();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}