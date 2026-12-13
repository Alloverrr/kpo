using System.Drawing;
using System.Windows.Forms;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls;

public class TrainersPanel : UserControl
{
    private readonly AppContext _ctx;
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        RowHeadersVisible = false
    };
    private readonly TextBox _txtFullName = new() { Width = 150, PlaceholderText = "ФИО" };
    private readonly TextBox _txtLogin = new() { Width = 100, PlaceholderText = "Логин" };
    private readonly TextBox _txtPassword = new() { Width = 100, PlaceholderText = "Пароль", UseSystemPasswordChar = true };
    private readonly TextBox _txtPhone = new() { Width = 120, PlaceholderText = "Телефон" };
    private readonly TextBox _txtSpec = new() { Width = 150, PlaceholderText = "Специализация" };

    public event Action? DataChanged;

    public TrainersPanel(AppContext ctx)
    {
        _ctx = ctx;
        _grid.Columns.Add("fio", "ФИО");
        _grid.Columns.Add("login", "Логин");
        _grid.Columns.Add("phone", "Телефон");
        _grid.Columns.Add("spec", "Специализация");

        var btnAdd = new Button { Text = "Добавить тренера", AutoSize = true };
        btnAdd.Click += BtnAdd_Click;

        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
        bar.Controls.AddRange(new Control[] { _txtFullName, _txtLogin, _txtPassword, _txtPhone, _txtSpec, btnAdd });

        Controls.Add(_grid);
        Controls.Add(bar);
        RefreshData();
    }

    public void RefreshData()
    {
        _grid.Rows.Clear();
        foreach (var t in _ctx.State.Users.OfType<Trainer>().OrderBy(t => t.FullName))
            _grid.Rows.Add(t.FullName, t.Login, t.Phone, t.Specialization);
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            _ctx.Auth.RegisterTrainer(_txtLogin.Text, _txtPassword.Text,
                                      _txtFullName.Text, _txtPhone.Text, _txtSpec.Text);
            foreach (var tb in new[] { _txtFullName, _txtLogin, _txtPassword, _txtPhone, _txtSpec })
                tb.Clear();
            RefreshData();
            DataChanged?.Invoke();
        }
        catch (Exception ex)
        {
            _ctx.Logger.Error(nameof(BtnAdd_Click), ex);
            MessageBox.Show(ex.Message, "Тренеры", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}