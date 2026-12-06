using System;
using System.Drawing;
using System.Windows.Forms;
using FitnessClubApp.Enums;

namespace FitnessClubApp.Controls
{
    public class AdminReportControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private RichTextBox rtbReport = null!;
        private Button btnRefresh = null!;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScroll = true;
            BuildUi();
            RefreshData();
        }

        private void BuildUi()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(16)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            rtbReport = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };

            btnRefresh = new Button
            {
                Text = "Обновить отчёт",
                Size = new Size(180, 36)
            };
            btnRefresh.Click += (_, _) => RefreshData();

            layout.Controls.Add(rtbReport, 0, 0);
            layout.Controls.Add(btnRefresh, 0, 1);
            Controls.Add(layout);
        }

        public void RefreshData()
        {
            if (rtbReport == null) return;

            if (_ctx.Auth.CurrentUser?.Role != UserRole.Admin)
            {
                rtbReport.Text = string.Empty;
                return;
            }

            decimal revenue = _ctx.Report.GetTotalRevenue();
            int attendance = _ctx.Report.GetTotalAttendanceCount();
            rtbReport.Text =
                $"Общая выручка (оплаченные заказы): {revenue} руб.{Environment.NewLine}" +
                $"Всего отмеченных посещений: {attendance}";
        }
    }
}