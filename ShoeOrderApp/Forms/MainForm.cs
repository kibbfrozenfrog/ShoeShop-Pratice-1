using Npgsql;
using ShoeOrderApp.Data;
using ShoeOrderApp.Models;

namespace ShoeOrderApp.Forms;

internal sealed class MainForm : Form
{
    private readonly Employee _employee;
    private readonly StoreRepository _repository = new();
    private readonly List<CartLine> _cart = [];
    private readonly TextBox _searchBox = new() { Width = 240, PlaceholderText = "Поиск по наименованию" };
    private readonly ComboBox _categoryBox = new() { Width = 185, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _sortBox = new() { Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoGenerateColumns = false, RowTemplate = { Height = 86 }
    };
    private readonly Label _countLabel = new() { AutoSize = true, Padding = new Padding(8) };
    private readonly System.Windows.Forms.Timer _searchTimer = new() { Interval = 250 };
    private bool _loadingFilters;
    private int _catalogRequestVersion;

    public MainForm(Employee employee)
    {
        _employee = employee;
        Text = "Система оформления заказа обуви";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1000, 650);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var top = new Panel { Dock = DockStyle.Fill, Height = 82, Padding = new Padding(12) };
        var filters = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = true };
        filters.Controls.AddRange([_searchBox, _categoryBox, _sortBox, _countLabel]);
        var employeeLabel = new Label
        {
            Text = $"Сотрудник: {_employee.FullName} ({RoleText(_employee.Role)})",
            AutoSize = true, Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Padding = new Padding(12, 8, 8, 0)
        };
        top.Controls.Add(filters);
        top.Controls.Add(employeeLabel);

        ConfigureGrid();

        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(12),
            FlowDirection = FlowDirection.LeftToRight
        };
        var openCardButton = new Button { Text = "Карточка товара", AutoSize = true };
        var cartButton = new Button { Name = "cartButton", Text = "Корзина (0)", AutoSize = true };
        var ordersButton = new Button { Text = "Заказы", AutoSize = true };
        var refreshButton = new Button { Text = "Обновить каталог", AutoSize = true };
        bottom.Controls.AddRange([openCardButton, cartButton, ordersButton, refreshButton]);

        root.Controls.Add(top, 0, 0);
        root.Controls.Add(_grid, 0, 1);
        root.Controls.Add(bottom, 0, 2);
        Controls.Add(root);

        _searchTimer.Tick += async (_, _) =>
        {
            _searchTimer.Stop();
            await LoadCatalogSafeAsync();
        };
        _searchBox.TextChanged += (_, _) =>
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        };
        _categoryBox.SelectedIndexChanged += async (_, _) =>
        {
            if (!_loadingFilters) await LoadCatalogSafeAsync();
        };
        _sortBox.SelectedIndexChanged += async (_, _) =>
        {
            if (!_loadingFilters) await LoadCatalogSafeAsync();
        };
        openCardButton.Click += async (_, _) => await OpenSelectedProductAsync();
        _grid.CellDoubleClick += async (_, _) => await OpenSelectedProductAsync();
        cartButton.Click += (_, _) => OpenCart();
        ordersButton.Click += (_, _) => OpenOrders();
        refreshButton.Click += async (_, _) => await LoadAllAsync();
        Shown += async (_, _) => await LoadAllAsync();
        FormClosed += (_, _) => _searchTimer.Dispose();
    }

    private static string RoleText(string role) => role == "Administrator" ? "Администратор" : "Менеджер";

    private void ConfigureGrid()
    {
        _grid.Columns.Add(new DataGridViewImageColumn
        {
            HeaderText = "Изображение", DataPropertyName = nameof(CatalogItem.Photo),
            ImageLayout = DataGridViewImageCellLayout.Zoom, Width = 130
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Артикул", DataPropertyName = nameof(CatalogItem.Article), Width = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Наименование", DataPropertyName = nameof(CatalogItem.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 180 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Категория", DataPropertyName = nameof(CatalogItem.CategoryName), Width = 150 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена, руб.", DataPropertyName = nameof(CatalogItem.DisplayPrice), Width = 120, DefaultCellStyle = { Format = "N2" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Количество", DataPropertyName = nameof(CatalogItem.Quantity), Width = 110 });
        _grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not CatalogItem product)
                return;
            var row = _grid.Rows[e.RowIndex];
            row.DefaultCellStyle.BackColor = product.Quantity <= 3 ? Color.MistyRose : Color.White;
            if (_grid.Columns[e.ColumnIndex].DataPropertyName == nameof(CatalogItem.DisplayPrice) && product.HasDiscount)
                e.CellStyle!.ForeColor = Color.Firebrick;
        };
    }

    private async Task LoadAllAsync()
    {
        _loadingFilters = true;
        try
        {
            var selectedCategory = (_categoryBox.SelectedItem as CategoryOption)?.CategoryId;
            var categories = await _repository.GetCategoriesAsync();
            _categoryBox.DataSource = categories;
            _categoryBox.SelectedItem = categories.FirstOrDefault(x => x.CategoryId == selectedCategory) ?? categories[0];

            _sortBox.Items.Clear();
            _sortBox.Items.AddRange(["Без сортировки", "Сначала дешевле", "Сначала дороже"]);
            _sortBox.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
            return;
        }
        finally
        {
            _loadingFilters = false;
        }
        await LoadCatalogSafeAsync();
    }

    private async Task LoadCatalogSafeAsync()
    {
        if (!IsHandleCreated || _categoryBox.SelectedItem is not CategoryOption category || _sortBox.Items.Count == 0)
            return;
        var requestVersion = ++_catalogRequestVersion;
        try
        {
            var sort = _sortBox.SelectedIndex == 1 ? "asc" : _sortBox.SelectedIndex == 2 ? "desc" : "none";
            var items = await _repository.GetCatalogAsync(_searchBox.Text, category.CategoryId, sort);
            if (requestVersion != _catalogRequestVersion)
                return;
            _grid.DataSource = items;
            _countLabel.Text = $"Найдено товаров: {items.Count}";
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private async Task OpenSelectedProductAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not CatalogItem product)
        {
            MessageBox.Show("Выберите товар в каталоге.", "Каталог", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var card = new ProductCardForm(product, _repository, _cart);
        if (card.ShowDialog(this) == DialogResult.OK)
            UpdateCartButtonText();
        await LoadCatalogSafeAsync();
    }

    private void OpenCart()
    {
        using var form = new CartForm(_employee, _cart);
        form.ShowDialog(this);
        UpdateCartButtonText();
        _ = LoadCatalogSafeAsync();
    }

    private void OpenOrders()
    {
        using var form = new OrdersForm(_employee);
        form.ShowDialog(this);
        _ = LoadCatalogSafeAsync();
    }

    private void UpdateCartButtonText()
    {
        var button = Controls.Find("cartButton", true).FirstOrDefault() as Button;
        if (button is not null) button.Text = $"Корзина ({_cart.Count})";
    }

    private void ShowDatabaseError(Exception ex)
    {
        MessageBox.Show(ex.Message, ex is NpgsqlException ? "Ошибка PostgreSQL" : "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
