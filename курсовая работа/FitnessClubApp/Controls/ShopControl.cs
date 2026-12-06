using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls
{
    public class ShopControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private ListBox lstProducts = null!;
        private NumericUpDown numQty = null!;
        private Button btnBuy = null!;

        public event Action? DataChanged;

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
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));

            lstProducts = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F)
            };

            var actionsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(8, 0, 0, 0)
            };

            var lblQty = new Label
            {
                Text = "Количество:",
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            numQty = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 50,
                Value = 1,
                Width = 120,
                Margin = new Padding(0, 0, 0, 14)
            };

            btnBuy = new Button
            {
                Text = "Купить",
                Size = new Size(190, 36)
            };
            btnBuy.Click += BtnBuy_Click;

            actionsPanel.Controls.AddRange([lblQty, numQty, btnBuy]);
            layout.Controls.Add(lstProducts, 0, 0);
            layout.Controls.Add(actionsPanel, 1, 0);
            Controls.Add(layout);
        }

        public void RefreshData()
        {
            if (lstProducts == null) return;

            lstProducts.Items.Clear();
            foreach (Product p in _ctx.State.Catalog)
            {
                string stockInfo = p.Type == ProductType.Goods ? $" (остаток: {p.StockQuantity})" : string.Empty;
                lstProducts.Items.Add($"{p.Name} lstProducts.Items.Add($\"{{p.Name}} [{{UiFormatter.FormatProductType(p.Type)}}] — {{p.Price}} руб.{{stockInfo}}\"); — {p.Price} руб.{stockInfo}");
            }
        }

        private Client? GetCurrentClient() =>
            _ctx.Auth.CurrentUser is { } user
                ? _ctx.State.Users.OfType<Client>().FirstOrDefault(c => c.Id == user.Id)
                : null;

        private void BtnBuy_Click(object? sender, EventArgs e)
        {
            if (lstProducts.SelectedIndex < 0 || GetCurrentClient() is not { } client) return;

            Product product = _ctx.State.Catalog[lstProducts.SelectedIndex];
            try
            {
                _ctx.Shop.BuyProduct(client, product, (int)numQty.Value);
                MessageBox.Show("Покупка успешно оформлена.", "Магазин",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}