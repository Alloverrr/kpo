using FitnessClubApp.Controls;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessClubApp.Forms;

public partial class ClientDetailsForm : Form
{
    public ClientDetailsForm(AppContext ctx, Client client)
    {
        Text = $"Клиент: {client.FullName}";
        Size = new Size(860, 640);
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(700, 480);
        Theme.Apply(this);
        DateTime now = DateTime.Now;
        var memberships = ctx.State.Memberships
            .Where(m => m.ClientId == client.Id)
            .OrderByDescending(m => m.StartDate)
            .ToList();
        var bookings = ctx.State.Bookings
            .Where(b => b.ClientId == client.Id)
            .Select(b => (Booking: b, Session: ctx.State.Sessions.FirstOrDefault(s => s.Id == b.SessionId)))
            .OrderByDescending(x => x.Session?.StartTime ?? x.Booking.BookedAt)
            .ToList();

        int activeCount = memberships.Count(m => m.IsActive(now));
        int remaining = memberships.Where(m => m.IsActive(now)).Sum(m => m.RemainingSessions);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(12)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        layout.Controls.Add(new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Text = $"{client.FullName}  |  Логин: {client.Login}  |  Телефон: {client.Phone}{Environment.NewLine}" +
                   $"Активных абонементов: {activeCount}, остаток занятий: {remaining}"
        }, 0, 0);

        layout.Controls.Add(Title("Абонементы"), 0, 1);

        var gridMemberships = CreateGrid("Название", "Вид", "Начало", "Окончание", "Осталось занятий", "Статус");
        foreach (var m in memberships)
        {
            bool active = m.IsActive(now);
            string status = active ? "Активен"
                          : m.Status == MembershipStatus.Frozen ? "Заморожен" : "Истёк";
            int i = gridMemberships.Rows.Add(
                m.Title,
                m.IsPersonal ? "Персональный" : "Групповой",
                m.StartDate.ToString("dd.MM.yyyy"),
                m.EndDate.ToString("dd.MM.yyyy"),
                m.RemainingSessions,
                status);
            if (!active) gridMemberships.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
        }
        layout.Controls.Add(gridMemberships, 0, 2);

        layout.Controls.Add(Title("Записи на занятия"), 0, 3);

        var gridBookings = CreateGrid("Занятие", "Дата и время", "Зал", "Статус");
        foreach (var (b, s) in bookings)
        {
            gridBookings.Rows.Add(
                s?.Title ?? "Тренировка удалена",
                s != null ? s.StartTime.ToString("dd.MM.yyyy HH:mm") : "—",
                s?.HallName ?? "—",
                UiFormatter.FormatBookingStatus(b.Status));
        }
        layout.Controls.Add(gridBookings, 0, 4);

        Controls.Add(layout);
    }

    private static Label Title(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        Margin = new Padding(0, 10, 0, 4)
    };

    private static DataGridView CreateGrid(params string[] headers)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            Font = new Font("Segoe UI", 9.5F)
        };
        foreach (var h in headers)
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = h });
        return grid;
    }
    }