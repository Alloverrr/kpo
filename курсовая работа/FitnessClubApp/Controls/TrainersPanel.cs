using System.Drawing;
using System.Windows.Forms;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls;

public class TrainersPanel : UserControl
{
    private readonly AppContext _ctx;
    private bool _refreshing;

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        RowHeadersVisible = false
    };
    private readonly TextBox _txtFullName = new() { Width = 150, PlaceholderText = "ФИО" };
    private readonly TextBox _txtLogin = new() { Width = 100, PlaceholderText = "Логин" };
    private readonly TextBox _txtPassword = new() { Width = 130, PlaceholderText = "Пароль", UseSystemPasswordChar = true };
    private readonly TextBox _txtPhone = new() { Width = 120, PlaceholderText = "Телефон" };
    private readonly TextBox _txtSpec = new() { Width = 150, PlaceholderText = "Специализация" };
    private readonly Button _btnAdd = new() { Text = "Добавить", AutoSize = true };
    private readonly Button _btnSave = new() { Text = "Сохранить изменения", AutoSize = true };
    private readonly Button _btnDelete = new() { Text = "Удалить", AutoSize = true };
    private readonly Button _btnNew = new() { Text = "Очистить форму", AutoSize = true };

    public event Action? DataChanged;

    private Trainer? SelectedTrainer => _grid.CurrentRow?.Tag as Trainer;

    public TrainersPanel(AppContext ctx)
    {
        _ctx = ctx;
        _grid.Columns.Add("fio", "ФИО");
        _grid.Columns.Add("login", "Логин");
        _grid.Columns.Add("phone", "Телефон");
        _grid.Columns.Add("spec", "Специализация");
        _grid.SelectionChanged += (_, _) => LoadSelected();

        _btnAdd.Click += BtnAdd_Click;
        _btnSave.Click += BtnSave_Click;
        _btnDelete.Click += BtnDelete_Click;
        _btnNew.Click += (_, _) => ClearForm();

        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
        bar.Controls.AddRange(new Control[]
        {
            _txtFullName, _txtLogin, _txtPassword, _txtPhone, _txtSpec,
            _btnAdd, _btnSave, _btnDelete, _btnNew
        });

        Controls.Add(_grid);
        Controls.Add(bar);
        RefreshData();
    }

    public void RefreshData()
    {
        _refreshing = true;
        _grid.Rows.Clear();
        foreach (var t in _ctx.State.Users.OfType<Trainer>().OrderBy(t => t.FullName))
        {
            int i = _grid.Rows.Add(t.FullName, t.Login, t.Phone, t.Specialization);
            _grid.Rows[i].Tag = t;
        }
        _grid.ClearSelection();
        _grid.CurrentCell = null;
        _refreshing = false;

        SetEditMode(false);
    }

    private void LoadSelected()
    {
        if (_refreshing) return;

        if (SelectedTrainer is not { } t)
        {
            SetEditMode(false);
            return;
        }

        _txtFullName.Text = t.FullName;
        _txtLogin.Text = t.Login;
        _txtPhone.Text = t.Phone;
        _txtSpec.Text = t.Specialization;
        _txtPassword.Clear();
        SetEditMode(true);
    }

    // режим редактирования: логин менять нельзя, добавлять нового нельзя
    private void SetEditMode(bool edit)
    {
        _txtLogin.Enabled = !edit;
        _btnAdd.Enabled = !edit;
        _btnSave.Enabled = edit;
        _btnDelete.Enabled = edit;
        _txtPassword.PlaceholderText = edit ? "Новый пароль (необязательно)" : "Пароль";
    }

    private void ClearForm()
    {
        _refreshing = true;
        _grid.ClearSelection();
        _grid.CurrentCell = null;
        _refreshing = false;

        foreach (var tb in new[] { _txtFullName, _txtLogin, _txtPassword, _txtPhone, _txtSpec })
            tb.Clear();
        SetEditMode(false);
    }

    private void Finish()
    {
        RefreshData();
        ClearForm();
        DataChanged?.Invoke();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            _ctx.Auth.RegisterTrainer(_txtLogin.Text, _txtPassword.Text,
                                      _txtFullName.Text, _txtPhone.Text, _txtSpec.Text);
            Finish();
        }
        catch (Exception ex) { ShowError(nameof(BtnAdd_Click), ex); }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (SelectedTrainer is not { } trainer) return;
        try
        {
            _ctx.Auth.UpdateTrainer(trainer, _txtFullName.Text, _txtPhone.Text,
                                    _txtSpec.Text, _txtPassword.Text);
            Finish();
        }
        catch (Exception ex) { ShowError(nameof(BtnSave_Click), ex); }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedTrainer is not { } trainer) return;

        var confirm = MessageBox.Show($"Удалить тренера «{trainer.FullName}»?", "Тренеры",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            _ctx.Auth.DeleteTrainer(trainer);
            Finish();
        }
        catch (Exception ex) { ShowError(nameof(BtnDelete_Click), ex); }
    }

    private void ShowError(string context, Exception ex)
    {
        _ctx.Logger.Error(context, ex);
        MessageBox.Show(ex.Message, "Тренеры", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}