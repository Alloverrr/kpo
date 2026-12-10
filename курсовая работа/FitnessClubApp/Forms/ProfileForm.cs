using FitnessClubApp.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp.Forms
{
    public class ProfileForm(AppContext ctx) : Form
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private TextBox _txtFullName = null!;
        private TextBox _txtPhone = null!;
        private TextBox _txtOldPassword = null!;
        private TextBox _txtNewPassword = null!;
        private Button _btnSave = null!;
        private Button _btnCancel = null!;

        public bool PasswordChanged { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BuildUi();
            Theme.Apply(this);
            LoadCurrentUserData();
        }

        private void BuildUi()
        {
            Text = "Редактирование профиля";
            Size = new Size(400, 340);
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
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            _txtFullName = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };
            _txtPhone = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };
            _txtOldPassword = new TextBox
            {
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = true,
                PlaceholderText = "Если меняете пароль",
                Font = new Font("Segoe UI", 9.5F)
            };
            _txtNewPassword = new TextBox
            {
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = true,
                PlaceholderText = "Новый пароль",
                Font = new Font("Segoe UI", 9.5F)
            };

            AddRow(layout, 0, "ФИО:", _txtFullName);
            AddRow(layout, 1, "Телефон:", _txtPhone);
            AddRow(layout, 2, "Текущий пароль:", _txtOldPassword);
            AddRow(layout, 3, "Новый пароль:", _txtNewPassword);

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 8, 0, 0)
            };

            _btnCancel = new Button { Text = "Отмена", Size = new Size(95, 30) };
            _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;

            _btnSave = new Button
            {
                Text = "Сохранить",
                Size = new Size(105, 30),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(8, 0, 0, 0)
            };
            _btnSave.Click += BtnSave_Click;

            buttonsPanel.Controls.AddRange([_btnCancel, _btnSave]);
            layout.Controls.Add(buttonsPanel, 0, 4);
            layout.SetColumnSpan(buttonsPanel, 2);

            Controls.Add(layout);
            AcceptButton = _btnSave;
            CancelButton = _btnCancel;
        }

        private static void AddRow(TableLayoutPanel layout, int row, string labelText, Control input)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            var lbl = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5F)
            };
            input.Margin = new Padding(0, 7, 0, 7);
            layout.Controls.Add(lbl, 0, row);
            layout.Controls.Add(input, 1, row);
        }

        private void LoadCurrentUserData()
        {
            var user = _ctx.Auth.CurrentUser;
            if (user == null) return;

            _txtFullName.Text = user.FullName;
            _txtPhone.Text = user.Phone;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                bool hasOld = !string.IsNullOrEmpty(_txtOldPassword.Text);
                bool hasNew = !string.IsNullOrEmpty(_txtNewPassword.Text);
                bool changingPassword = hasOld || hasNew;

                if (changingPassword && (!hasOld || !hasNew))
                    throw new ArgumentException("Для смены пароля укажите и текущий, и новый пароль.");

                _ctx.Auth.UpdateProfile(_txtFullName.Text, _txtPhone.Text);

                if (changingPassword)
                {
                    _ctx.Auth.ChangePassword(_txtOldPassword.Text, _txtNewPassword.Text);
                    PasswordChanged = true;
                }

                _ctx.SaveAll();

                _txtOldPassword.Clear();
                _txtNewPassword.Clear();

                MessageBox.Show(
                    PasswordChanged
                        ? "Профиль сохранён, пароль изменён. Выполните вход с новым паролем."
                        : "Данные профиля обновлены.",
                    "Профиль",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnSave_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка сохранения профиля",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}