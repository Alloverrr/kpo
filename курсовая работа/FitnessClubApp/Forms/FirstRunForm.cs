using System.Drawing;
using System.Windows.Forms;
using FitnessClubApp.Controls;
namespace FitnessClubApp.Forms;

public partial class FirstRunForm : Form
{
    private readonly AppContext _ctx;
    private readonly TextBox _txtFullName = new() { Width = 220 };
    private readonly TextBox _txtLogin = new() { Width = 220 };
    private readonly TextBox _txtPassword = new() { Width = 220, UseSystemPasswordChar = true };
    private readonly TextBox _txtPhone = new() { Width = 220 };
    public FirstRunForm(AppContext ctx)
    {
        _ctx = ctx;
        Text = "Первый запуск: создание администратора";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(400, 250);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16) };
        AddRow(layout, "ФИО:", _txtFullName);
        AddRow(layout, "Логин:", _txtLogin);
        AddRow(layout, "Пароль:", _txtPassword);
        AddRow(layout, "Телефон:", _txtPhone);

        var btn = new Button { Text = "Создать", Size = new Size(100, 30) };
        btn.Click += BtnCreate_Click;
        layout.Controls.Add(btn, 1, 4);
        Controls.Add(layout);
        AcceptButton = btn;
        Theme.Apply(this);
    }

    private static void AddRow(TableLayoutPanel layout, string label, Control input)
    {
        layout.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 8, 0) });
        layout.Controls.Add(input);
    }

    private void BtnCreate_Click(object? sender, EventArgs e)
    {
        try
        {
            _ctx.Auth.CreateFirstAdmin(_txtLogin.Text, _txtPassword.Text, _txtFullName.Text, _txtPhone.Text);
            _ctx.SaveAll();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _ctx.Logger.Error(nameof(BtnCreate_Click), ex);
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}