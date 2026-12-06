using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls
{
    public class CabinetControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private RichTextBox rtbCabinet = null!;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScroll = true;
            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            rtbCabinet = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(16)
            };

            var wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16)
            };
            wrapper.Controls.Add(rtbCabinet);
            Controls.Add(wrapper);
        }

        private Client? GetCurrentClient() =>
            _ctx.Auth.CurrentUser is { } user
                ? _ctx.State.Users.OfType<Client>().FirstOrDefault(c => c.Id == user.Id)
                : null;

        public void RefreshData()
        {
            if (rtbCabinet == null) return;

            var client = GetCurrentClient();
            if (client == null)
            {
                rtbCabinet.Text = string.Empty;
                return;
            }

            var memberships = _ctx.State.Memberships.Where(m => m.ClientId == client.Id).ToList();
            var orders = _ctx.Shop.GetClientOrders(client.Id);
            var history = _ctx.Attendance.GetHistoryForClient(client.Id);

            string memText = memberships.Count == 0
             ? "  Нет абонементов"
             : string.Join(Environment.NewLine, memberships.Select(m =>
             $"  • {m.Title} ({UiFormatter.FormatMembershipStatus(m.Status)}) — до {m.EndDate:dd.MM.yyyy}, занятий: {m.RemainingSessions}"));

            string ordText = orders.Count == 0
                ? "  Нет заказов"
                : string.Join(Environment.NewLine, orders.Select(o =>
                    $"  • {o.CreatedAt:dd.MM.yyyy HH:mm} | {o.ProductNameSnapshot} x{o.Quantity} = {o.TotalAmount} руб."));

            string attText = history.Count == 0
                ? "  Нет записей посещений"
                : string.Join(Environment.NewLine, history.Select(b =>
                {
                    var sess = _ctx.State.Sessions.FirstOrDefault(s => s.Id == b.SessionId);
                    string title = sess != null ? $"{sess.Title} ({sess.StartTime:dd.MM HH:mm})" : b.SessionId.ToString();
                    return $"  • {title} — {UiFormatter.FormatBookingStatus(b.Status)}";
                }));

            rtbCabinet.Text =
                $"Абонементы:{Environment.NewLine}{memText}{Environment.NewLine}{Environment.NewLine}" +
                $"Заказы:{Environment.NewLine}{ordText}{Environment.NewLine}{Environment.NewLine}" +
                $"Записи и посещения:{Environment.NewLine}{attText}";
        }
    }
}