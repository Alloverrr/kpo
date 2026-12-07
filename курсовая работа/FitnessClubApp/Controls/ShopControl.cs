using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;

namespace FitnessClubApp.Controls
{
    public class ShopControl(AppContext ctx) : UserControl
    {
        private readonly AppContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));

        private DataGridView _gridProducts = null!;
        private NumericUpDown _numQty = null!;
        private Label _lblTotal = null!;
        private Button _btnBuy = null!;
        private List<Product> _visibleProducts = [];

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
                Padding = new Padding(14)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            _gridProducts = new DataGridView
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
            _gridProducts.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Название", FillWeight = 38 },
                new DataGridViewTextBoxColumn { HeaderText = "Тип", FillWeight = 24 },
                new DataGridViewTextBoxColumn { HeaderText = "Цена (руб.)", FillWeight = 18 },
                new DataGridViewTextBoxColumn { HeaderText = "Наличие", FillWeight = 20 }
            );

            var sidePanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 0, 0, 0)
            };

            var lblQty = new Label
            {
                Text = "Количество:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 6)
            };

            _numQty = new NumericUpDown
            {
                Width = 140,
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 0, 0, 12)
            };

            _lblTotal = new Label
            {
                Text = "Итого: 0.00 руб.",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 14)
            };

            _gridProducts.SelectionChanged += (_, _) => UpdateTotalPreview();
            _numQty.ValueChanged += (_, _) => UpdateTotalPreview();

            _btnBuy = new Button
            {
                Text = "Купить",
                Size = new Size(160, 38),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            _btnBuy.Click += BtnBuy_Click;

            sidePanel.Controls.AddRange([lblQty, _numQty, _lblTotal, _btnBuy]);

            layout.Controls.Add(_gridProducts, 0, 0);
            layout.Controls.Add(sidePanel, 1, 0);

            Controls.Add(layout);
        }

        public void RefreshData()
        {
            if (_gridProducts == null) return;

            _gridProducts.Rows.Clear();
            _visibleProducts = [.. _ctx.State.Catalog];

            bool isClient = _ctx.Auth.CurrentUser is Client;
            _btnBuy.Enabled = isClient;

            foreach (var p in _visibleProducts)
            {
                string availability = p.Type == ProductType.Goods
                    ? $"{p.StockQuantity} шт."
                    : "Доступно";

                _gridProducts.Rows.Add(
                    p.Name,
                    UiFormatter.FormatProductType(p.Type),
                    $"{p.Price:0.00}",
                    availability);
            }

            UpdateTotalPreview();
        }

        private void UpdateTotalPreview()
        {
            if (_lblTotal == null) return;

            if (_gridProducts.CurrentRow == null)
            {
                _lblTotal.Text = "Итого: 0.00 руб.";
                return;
            }

            int idx = _gridProducts.CurrentRow.Index;
            if (idx < 0 || idx >= _visibleProducts.Count)
            {
                _lblTotal.Text = "Итого: 0.00 руб.";
                return;
            }

            decimal total = _visibleProducts[idx].Price * _numQty.Value;
            _lblTotal.Text = $"Итого: {total:0.00} руб.";
        }

        private void BtnBuy_Click(object? sender, EventArgs e)
        {
            if (_ctx.Auth.CurrentUser is not Client client)
            {
                MessageBox.Show("Покупки доступны только клиентам.", "Магазин",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_gridProducts.CurrentRow == null) return;
            int idx = _gridProducts.CurrentRow.Index;
            if (idx < 0 || idx >= _visibleProducts.Count) return;

            var product = _visibleProducts[idx];
            int quantity = (int)_numQty.Value;
            decimal total = product.Price * quantity;

            var confirm = MessageBox.Show(
                $"Купить «{product.Name}» ({quantity} шт.) на сумму {total:0.00} руб.?",
                "Подтверждение покупки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _ctx.Shop.BuyProduct(client, product, quantity);
                MessageBox.Show("Покупка успешно оформлена.", "Магазин",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnBuy_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка покупки",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}