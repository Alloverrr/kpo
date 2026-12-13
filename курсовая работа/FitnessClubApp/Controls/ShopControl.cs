using System;
using System.Collections.Generic;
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

        private DataGridView _gridProducts = null!;
        private DataGridView _gridCart = null!;
        private NumericUpDown _numQty = null!;
        private Label _lblTotal = null!;
        private Label _lblCartTotal = null!;
        private Button _btnAdd = null!;
        private Button _btnRemove = null!;
        private Button _btnClear = null!;
        private Button _btnCheckout = null!;

        private readonly List<CartItem> _cart = [];

        public event Action? DataChanged;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScroll = true;
            BuildUi();
            RefreshData();
        }

        private static DataGridView CreateGrid(params DataGridViewColumn[] columns)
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
            grid.Columns.AddRange(columns);
            return grid;
        }

        private static Label CreateTitle(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Margin = new Padding(0, 6, 0, 4)
        };

        private static Button CreateButton(string text, bool bold = false) => new()
        {
            Text = text,
            Size = new Size(190, 34),
            Font = new Font("Segoe UI", 9.5F, bold ? FontStyle.Bold : FontStyle.Regular),
            Margin = new Padding(0, 0, 0, 8)
        };

        private void BuildUi()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            // левая часть: каталог и корзина
            var left = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            _gridProducts = CreateGrid(
                new DataGridViewTextBoxColumn { HeaderText = "Название", FillWeight = 38 },
                new DataGridViewTextBoxColumn { HeaderText = "Тип", FillWeight = 24 },
                new DataGridViewTextBoxColumn { HeaderText = "Цена (руб.)", FillWeight = 18 },
                new DataGridViewTextBoxColumn { HeaderText = "Наличие", FillWeight = 20 });

            _gridCart = CreateGrid(
                new DataGridViewTextBoxColumn { HeaderText = "Товар", FillWeight = 55 },
                new DataGridViewTextBoxColumn { HeaderText = "Кол-во", FillWeight = 15 },
                new DataGridViewTextBoxColumn { HeaderText = "Сумма (руб.)", FillWeight = 30 });

            left.Controls.Add(CreateTitle("Каталог"), 0, 0);
            left.Controls.Add(_gridProducts, 0, 1);
            left.Controls.Add(CreateTitle("Корзина"), 0, 2);
            left.Controls.Add(_gridCart, 0, 3);

            // правая часть: количество и кнопки
            var side = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 0, 0, 0)
            };

            _numQty = new NumericUpDown
            {
                Width = 140,
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 0, 0, 8)
            };

            _lblTotal = new Label
            {
                Text = "Сумма позиции: 0.00 руб.",
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 12)
            };

            _lblCartTotal = new Label
            {
                Text = "Итого в корзине: 0.00 руб.",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(0, 14, 0, 8)
            };

            _btnAdd = CreateButton("Добавить в корзину");
            _btnRemove = CreateButton("Убрать из корзины");
            _btnClear = CreateButton("Очистить корзину");
            _btnCheckout = CreateButton("Оформить покупку", bold: true);

            _gridProducts.SelectionChanged += (_, _) =>
            {
                _numQty.Value = 1;
                UpdateTotalPreview();
            };
            _numQty.ValueChanged += (_, _) => UpdateTotalPreview();
            _btnAdd.Click += BtnAdd_Click;
            _btnRemove.Click += BtnRemove_Click;
            _btnClear.Click += BtnClear_Click;
            _btnCheckout.Click += BtnCheckout_Click;

            side.Controls.AddRange([
                CreateTitle("Количество:"), _numQty, _lblTotal, _btnAdd,
                _btnRemove, _btnClear, _lblCartTotal, _btnCheckout]);

            layout.Controls.Add(left, 0, 0);
            layout.Controls.Add(side, 1, 0);
            Controls.Add(layout);
        }

        public void RefreshData()
        {
            if (_gridProducts == null) return;

            _gridProducts.Rows.Clear();

            // если позицию удалили из каталога, убираем её и из корзины
            _cart.RemoveAll(i => !_ctx.State.Catalog.Contains(i.Product));

            foreach (var p in _ctx.State.Catalog)
            {
                string availability = p.Type == ProductType.Goods
                    ? $"{p.StockQuantity} шт."
                    : "Доступно";

                int i = _gridProducts.Rows.Add(
                    p.Name,
                    UiFormatter.FormatProductType(p.Type),
                    $"{p.Price:0.00}",
                    availability);
                _gridProducts.Rows[i].Tag = p;
            }

            UpdateTotalPreview();
            UpdateCartView();
        }

        private void UpdateTotalPreview()
        {
            if (_lblTotal == null) return;

            decimal price = (_gridProducts.CurrentRow?.Tag as Product)?.Price ?? 0;
            _lblTotal.Text = $"Сумма позиции: {price * _numQty.Value:0.00} руб.";
        }

        private void UpdateCartView()
        {
            _gridCart.Rows.Clear();
            foreach (var item in _cart)
            {
                int i = _gridCart.Rows.Add(item.Product.Name, item.Quantity, $"{item.Total:0.00}");
                _gridCart.Rows[i].Tag = item;
            }

            _lblCartTotal.Text = $"Итого в корзине: {_cart.Sum(i => i.Total):0.00} руб.";

            bool isClient = _ctx.Auth.CurrentUser is Client;
            bool hasItems = _cart.Count > 0;
            _btnAdd.Enabled = isClient;
            _btnRemove.Enabled = isClient && hasItems;
            _btnClear.Enabled = isClient && hasItems;
            _btnCheckout.Enabled = isClient && hasItems;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (_gridProducts.CurrentRow?.Tag is not Product product) return;

            int quantity = (int)_numQty.Value;
            var existing = _cart.FirstOrDefault(i => i.Product.Id == product.Id);
            int inCart = existing?.Quantity ?? 0;

            if (product.Type == ProductType.Goods && inCart + quantity > product.StockQuantity)
            {
                MessageBox.Show(
                    $"На складе только {product.StockQuantity} шт., в корзине уже {inCart}.",
                    "Магазин", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
                existing.Quantity += quantity;
            else
                _cart.Add(new CartItem(product, quantity));

            _numQty.Value = 1;
            UpdateCartView();
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (_gridCart.CurrentRow?.Tag is not CartItem item) return;
            _cart.Remove(item);
            UpdateCartView();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            _cart.Clear();
            UpdateCartView();
        }

        private void BtnCheckout_Click(object? sender, EventArgs e)
        {
            if (_ctx.Auth.CurrentUser is not Client client)
            {
                MessageBox.Show("Покупки доступны только клиентам.", "Магазин",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_cart.Count == 0) return;

            string lines = string.Join(Environment.NewLine,
                _cart.Select(i => $"• {i.Product.Name} × {i.Quantity} = {i.Total:0.00} руб."));
            decimal total = _cart.Sum(i => i.Total);

            var confirm = MessageBox.Show(
                $"Оформить покупку?{Environment.NewLine}{Environment.NewLine}{lines}" +
                $"{Environment.NewLine}{Environment.NewLine}Итого: {total:0.00} руб.",
                "Подтверждение покупки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _ctx.Shop.BuyCart(client, _cart);
                _cart.Clear();
                MessageBox.Show("Покупка успешно оформлена.", "Магазин",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                DataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _ctx.Logger.Error(nameof(BtnCheckout_Click), ex);
                MessageBox.Show(ex.Message, "Ошибка покупки",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}