using Npgsql;
using ShoeOrderApp.Data;
using ShoeOrderApp.Models;
using ShoeOrderApp.Services;

namespace ShoeOrderApp.Forms;

internal sealed class CartForm : Form
{
    private readonly Employee _employee;
    private readonly List<CartLine> _cart;
    private readonly StoreRepository _repository = new();
    private readonly OrderService _service = new();
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false
    };
    private readonly ComboBox _customerBox = new() { Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _totalLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
    private readonly Button _placeButton = new() { Text = "Оформить заказ", AutoSize = true, Enabled = false };

    public CartForm(Employee employee, List<CartLine> cart)
    {
        _employee = employee;
        _cart = cart;
        Text = "Корзина и оформление заказа";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(900, 540);
        ConfigureGrid();

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 112, Padding = new Padding(12), WrapContents = true };
        var removeButton = new Button { Text = "Убрать позицию", AutoSize = true };
        var backButton = new Button { Text = "Назад в каталог", AutoSize = true };
        bottom.Controls.AddRange([
            new Label { Text = "Покупатель:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) },
            _customerBox, removeButton, _totalLabel, _placeButton, backButton
        ]);
        Controls.Add(_grid);
        Controls.Add(bottom);

        removeButton.Click += (_, _) => RemoveSelected();
        _placeButton.Click += PlaceOrder_Click;
        backButton.Click += (_, _) => Close();
        Shown += async (_, _) => await LoadCustomersAsync();
        LoadCart();
    }

    private void ConfigureGrid()
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Товар", DataPropertyName = nameof(CartLine.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Размер", DataPropertyName = nameof(CartLine.SizeValue), Width = 90 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Количество", DataPropertyName = nameof(CartLine.Quantity), Width = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = nameof(CartLine.UnitPrice), Width = 110, DefaultCellStyle = { Format = "N2" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = nameof(CartLine.LineTotal), Width = 120, DefaultCellStyle = { Format = "N2" } });
    }

    private async Task LoadCustomersAsync()
    {
        try
        {
            var customers = await _repository.GetCustomersAsync();
            _customerBox.DataSource = customers;
            _customerBox.DisplayMember = nameof(CustomerOption.FullName);
            _customerBox.ValueMember = nameof(CustomerOption.CustomerId);
            _placeButton.Enabled = customers.Count > 0 && _cart.Count > 0;
            if (customers.Count == 0)
                MessageBox.Show("В справочнике покупателей нет записей.", "Покупатели", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            _placeButton.Enabled = false;
            MessageBox.Show(ex.Message, ex is NpgsqlException ? "Ошибка PostgreSQL" : "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadCart()
    {
        _grid.DataSource = null;
        _grid.DataSource = _cart.ToList();
        _totalLabel.Text = $"Итого: {_cart.Sum(x => x.LineTotal):N2} руб.";
        _placeButton.Enabled = _cart.Count > 0 && _customerBox.Items.Count > 0;
    }

    private void RemoveSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is not CartLine selected)
            return;
        var line = _cart.FirstOrDefault(x => x.ProductSizeId == selected.ProductSizeId);
        if (line is not null) _cart.Remove(line);
        LoadCart();
    }

    private async void PlaceOrder_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0 || _customerBox.SelectedItem is not CustomerOption customer)
        {
            MessageBox.Show("Добавьте товары и выберите покупателя.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _placeButton.Enabled = false;
        try
        {
            var orderNumber = await _service.CreateOrderAsync(customer.CustomerId, _employee, _cart);
            _cart.Clear();
            MessageBox.Show($"Заказ {orderNumber} оформлен. Складские остатки обновлены.", "Заказ создан", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (NpgsqlException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка PostgreSQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось оформить заказ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            if (!IsDisposed) _placeButton.Enabled = _cart.Count > 0 && _customerBox.Items.Count > 0;
        }
    }
}
