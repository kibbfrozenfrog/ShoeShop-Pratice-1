using ShoeOrderApp.Data;
using ShoeOrderApp.Models;

namespace ShoeOrderApp.Forms;

internal sealed class ProductCardForm : Form
{
    private readonly CatalogItem _product;
    private readonly StoreRepository _repository;
    private readonly List<CartLine> _cart;
    private readonly ComboBox _sizeBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private readonly NumericUpDown _quantity = new() { Minimum = 1, Maximum = 1, Value = 1, Width = 90 };
    private readonly Button _addButton = new() { Text = "Добавить в корзину", AutoSize = true, Enabled = false };
    private List<SizeOption> _sizes = [];

    public ProductCardForm(CatalogItem product, StoreRepository repository, List<CartLine> cart)
    {
        _product = product;
        _repository = repository;
        _cart = cart;
        Text = "Карточка товара";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(650, 420);
        MinimumSize = new Size(650, 420);

        var photo = new PictureBox { Image = product.Photo, SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(20, 20), Size = new Size(230, 220), BorderStyle = BorderStyle.FixedSingle };
        var name = new Label { Text = product.ProductName, Font = new Font("Segoe UI", 15, FontStyle.Bold), Location = new Point(275, 22), Size = new Size(340, 65) };
        var details = new Label
        {
            Text = $"Артикул: {product.Article}\nБренд: {product.Brand}\nКатегория: {product.CategoryName}\nЦена: {product.DisplayPrice:N2} руб." + (product.HasDiscount ? " (скидка 25%)" : "") + $"\nВсего на складе: {product.Quantity}\n\n{product.Description}",
            Location = new Point(278, 92),
            Size = new Size(340, 132),
            Font = new Font("Segoe UI", 10)
        };
        var sizeLabel = new Label { Text = "Размер:", AutoSize = true, Location = new Point(278, 255) };
        _sizeBox.Location = new Point(345, 250);
        var quantityLabel = new Label { Text = "Количество:", AutoSize = true, Location = new Point(278, 295) };
        _quantity.Location = new Point(375, 290);
        _addButton.Location = new Point(278, 350);
        var close = new Button { Text = "Назад в каталог", AutoSize = true, Location = new Point(510, 350) };

        _sizeBox.SelectedIndexChanged += (_, _) => UpdateStockLimit();
        _addButton.Click += AddButton_Click;
        close.Click += (_, _) => Close();
        Controls.AddRange([photo, name, details, sizeLabel, _sizeBox, quantityLabel, _quantity, _addButton, close]);
        Shown += async (_, _) => await LoadSizesAsync();
    }

    private async Task LoadSizesAsync()
    {
        try
        {
            _sizes = await _repository.GetSizesAsync(_product.ProductId);
            _sizeBox.DataSource = _sizes;
            _sizeBox.DisplayMember = nameof(SizeOption.SizeValue);
            if (_sizes.Count == 0)
                MessageBox.Show("Для товара не загружены размеры/остатки.", "Карточка товара", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateStockLimit();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка загрузки размеров", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateStockLimit()
    {
        if (_sizeBox.SelectedItem is not SizeOption size || size.StockQuantity <= 0)
        {
            _quantity.Minimum = 1;
            _quantity.Maximum = 1;
            _quantity.Value = 1;
            _addButton.Enabled = false;
            return;
        }
        _quantity.Maximum = Math.Max(1, size.StockQuantity);
        if (_quantity.Value > _quantity.Maximum) _quantity.Value = _quantity.Maximum;
        _addButton.Enabled = true;
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        if (_sizeBox.SelectedItem is not SizeOption size || size.StockQuantity <= 0)
            return;
        var quantity = (int)_quantity.Value;
        var existing = _cart.FirstOrDefault(x => x.ProductSizeId == size.ProductSizeId);
        if (existing is not null)
        {
            if (existing.Quantity + quantity > size.StockQuantity)
            {
                MessageBox.Show("В корзине будет превышен доступный остаток.", "Проверка количества", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            existing.Quantity += quantity;
        }
        else
        {
            _cart.Add(new CartLine
            {
                ProductSizeId = size.ProductSizeId,
                ProductName = _product.ProductName,
                SizeValue = size.SizeValue,
                UnitPrice = _product.DisplayPrice,
                Quantity = quantity
            });
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}
