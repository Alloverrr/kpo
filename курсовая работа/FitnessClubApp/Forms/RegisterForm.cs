using FitnessClubApp.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp.Forms
{
    public partial class RegisterForm(AppContext ctx) : Form
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private TextBox _txtLogin = null!;
        private TextBox _txtPassword = null!;
        private TextBox _txtFullName = null!;
        private TextBox _txtPhone = null!;
        private Button _btnRegister = null!;
        private Button _btnCancel = null!;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BuildUi();
            Theme.Apply(this);
        }

        private void BuildUi()
        {
            Text = "Регистрация клиента";
            Size = new Size(380, 310);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(16)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            _txtLogin = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };
            _txtPassword = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 9.5F) };
            _txtFullName = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };
            _txtPhone = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };

            AddRow(layout, 0, "Логин:", _txtLogin);
            AddRow(layout, 1, "Пароль:", _txtPassword);
            AddRow(layout, 2, "ФИО:", _txtFullName);
            AddRow(layout, 3, "Телефон:", _txtPhone);

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 10, 0, 0)
            };

            _btnCancel = new Button { Text = "Отмена", Size = new Size(95, 30) };
            _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;

            _btnRegister = new Button
            {
                Text = "Создать",
                Size = new Size(105, 30),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(8, 0, 0, 0)
            };
            _btnRegister.Click += BtnRegister_Click;

            buttonsPanel.Controls.AddRange([_btnCancel, _btnRegister]);
            layout.Controls.Add(buttonsPanel, 0, 4);
            layout.SetColumnSpan(buttonsPanel, 2);

            Controls.Add(layout);
            AcceptButton = _btnRegister;
            CancelButton = _btnCancel;
        }

        private static void AddRow(TableLayoutPanel layout, int row, string labelText, Control input)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            var lbl = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5F)
            };
            input.Margin = new Padding(0, 6, 0, 6);
            layout.Controls.Add(lbl, 0, row);
            layout.Controls.Add(input, 1, row);
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            try
            {
                _ctx.Auth.RegisterClient(
                    _txtLogin.Text,
                    _txtPassword.Text,
                    _txtFullName.Text,
                    _txtPhone.Text);

                _ctx.SaveAll();
                MessageBox.Show("Аккаунт клиента создан.", "Регистрация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnRegister_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка регистрации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}