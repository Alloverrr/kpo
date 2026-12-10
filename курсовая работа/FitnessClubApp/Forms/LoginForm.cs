using FitnessClubApp.Controls;
using FitnessClubApp.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AppContext _ctx;

        private TextBox _txtLogin = null!;
        private TextBox _txtPassword = null!;
        private CheckBox _chkShowPassword = null!;
        private Label _lblError = null!;
        private Button _btnLogin = null!;
        private Button _btnRegister = null!;

        public LoginForm(AppContext ctx)
        {
            _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
            InitializeComponent();
            BuildUi();
            Theme.Apply(this);

            if (!string.IsNullOrWhiteSpace(_ctx.Settings.LastLogin))
            {
                _txtLogin.Text = _ctx.Settings.LastLogin;
            }
        }

        private void BuildUi()
        {
            Text = "Фитнес-клуб — Вход";
            Size = new Size(400, 315);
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

            _txtLogin = new TextBox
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

            _txtPassword = new TextBox
            {
                Location = new Point(28, 140),
                Width = 330,
                UseSystemPasswordChar = true
            };

            _chkShowPassword = new CheckBox
            {
                Text = "Показать пароль",
                Location = new Point(28, 168),
                AutoSize = true
            };
            _chkShowPassword.CheckedChanged += (_, _) =>
            {
                _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
            };

            _lblError = new Label
            {
                ForeColor = Color.Firebrick,
                Location = new Point(28, 194),
                Size = new Size(330, 20)
            };

            _btnLogin = new Button
            {
                Text = "Войти",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(28, 222),
                Size = new Size(160, 34)
            };
            _btnLogin.Click += BtnLogin_Click;

            _btnRegister = new Button
            {
                Text = "Регистрация",
                Location = new Point(198, 222),
                Size = new Size(160, 34)
            };
            _btnRegister.Click += BtnRegister_Click;

            AcceptButton = _btnLogin;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblLogin, _txtLogin,
                lblPass, _txtPassword, _chkShowPassword,
                _lblError, _btnLogin, _btnRegister
            });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            _lblError.Text = string.Empty;

            string login = _txtLogin.Text.Trim();
            string password = _txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                _lblError.Text = "Введите логин и пароль.";
                return;
            }

            var user = _ctx.Auth.Login(login, password);
            if (user == null)
            {
                _lblError.Text = "Неверный логин или пароль.";
                return;
            }

            SaveLastLogin(login);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            _lblError.Text = string.Empty;

            using var registerForm = new RegisterForm(_ctx);
            if (registerForm.ShowDialog(this) == DialogResult.OK && _ctx.Auth.CurrentUser != null)
            {
                SaveLastLogin(_ctx.Auth.CurrentUser.Login);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void SaveLastLogin(string login)
        {
            try
            {
                _ctx.Settings.LastLogin = login;
                _ctx.Settings.Save();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(SaveLastLogin), ex);
            }
        }
    }
}