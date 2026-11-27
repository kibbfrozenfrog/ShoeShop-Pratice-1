using Npgsql;
using ShoeOrderApp.Data;
using ShoeOrderApp.Models;
using ShoeOrderApp.Services;

namespace ShoeOrderApp.Forms;

internal sealed class OrdersForm : Form
{
    private readonly Employee _employee;
    private readonly StoreRepository _repository = new();
    private readonly OrderService _service = new();
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false
    };
    private readonly DateTimePicker _datePicker = new()
    {
        Width = 180, Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd.MM.yyyy HH:mm", ShowUpDown = true
    };
    private readonly ComboBox _customerBox = new() { Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _statusBox = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _saveChanges = new() { Text = "Сохранить изменения", AutoSize = true };
    private readonly Button _detailsButton = new() { Text = "Состав заказа", AutoSize = true, Enabled = false };
    private readonly Button _deleteButton = new() { Text = "Удалить заказ", AutoSize = true };
    private readonly Button _recalculateButton = new() { Text = "Пересчитать остатки", AutoSize = true };
    private bool _loading;

    public OrdersForm(Employee employee)
    {
        _employee = employee;
        Text = "Заказы";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1160, 650);
        MinimumSize = new Size(980, 560);
        ConfigureGrid();

        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 142, Padding = new Padding(10),
            WrapContents = true, AutoScroll = true
        };
        bottom.Controls.AddRange([
            new Label { Text = "Дата заказа:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) },
            _datePicker,
            new Label { Text = "Покупатель:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) },
            _customerBox,
            new Label { Text = "Статус:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) },
            _statusBox,
            _saveChanges, _detailsButton, _deleteButton, _recalculateButton,
            new Button { Text = "Назад", AutoSize = true, Name = "backButton" }
        ]);
        Controls.Add(_grid);
        Controls.Add(bottom);

        _saveChanges.Click += SaveChanges_Click;
        _detailsButton.Click += DetailsButton_Click;
        _deleteButton.Click += DeleteButton_Click;
        _recalculateButton.Click += RecalculateButton_Click;
        _grid.SelectionChanged += (_, _) => CopySelectedOrder();
        bottom.Controls[^1].Click += (_, _) => Close();
        Shown += async (_, _) => await LoadDataAsync();

        _deleteButton.Visible = _employee.IsAdministrator;
        _recalculateButton.Visible = _employee.IsAdministrator;
    }

    private void ConfigureGrid()
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "№ заказа", DataPropertyName = nameof(OrderRow.OrderNumber), Width = 190 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = nameof(OrderRow.OrderDate), Width = 145, DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Покупатель", DataPropertyName = nameof(OrderRow.CustomerName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 150 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = nameof(OrderRow.StatusText), Width = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма, руб.", DataPropertyName = nameof(OrderRow.Total), Width = 120, DefaultCellStyle = { Format = "N2" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сотрудник", DataPropertyName = nameof(OrderRow.EmployeeName), Width = 170 });
    }

    private async Task LoadDataAsync()
    {
        _loading = true;
        try
        {
            var customers = await _repository.GetCustomersAsync();
            _customerBox.DataSource = customers;
            _customerBox.DisplayMember = nameof(CustomerOption.FullName);
            _customerBox.ValueMember = nameof(CustomerOption.CustomerId);

            var statuses = new List<OrderStatusOption>
            {
                new("New", "Новый"),
                new("Completed", "Завершён"),
                new("Cancelled", "Отменён")
            };
            _statusBox.DataSource = statuses;
            _statusBox.DisplayMember = nameof(OrderStatusOption.DisplayName);
            _statusBox.ValueMember = nameof(OrderStatusOption.Code);

            await LoadOrdersAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex, "Загрузка заказов");
        }
        finally
        {
            _loading = false;
            CopySelectedOrder();
        }
    }

    private async Task LoadOrdersAsync()
    {
        try
        {
            _grid.DataSource = await _repository.GetOrdersAsync(_employee);
            CopySelectedOrder();
        }
        catch (Exception ex)
        {
            ShowError(ex, "Загрузка заказов");
        }
    }

    private void CopySelectedOrder()
    {
        if (_loading)
            return;
        if (_grid.CurrentRow?.DataBoundItem is not OrderRow selected)
        {
            _detailsButton.Enabled = false;
            _saveChanges.Enabled = false;
            _deleteButton.Enabled = false;
            return;
        }

        _datePicker.Value = selected.OrderDate < _datePicker.MinDate
            ? _datePicker.MinDate
            : selected.OrderDate > _datePicker.MaxDate ? _datePicker.MaxDate : selected.OrderDate;
        _customerBox.SelectedValue = selected.CustomerId;
        _statusBox.SelectedValue = selected.Status;
        _detailsButton.Enabled = true;
        _saveChanges.Enabled = true;
        _deleteButton.Enabled = _employee.IsAdministrator;
    }

    private async void SaveChanges_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not OrderRow selected ||
            _customerBox.SelectedItem is not CustomerOption customer ||
            _statusBox.SelectedItem is not OrderStatusOption status)
        {
            MessageBox.Show("Выберите заказ, покупателя и статус.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _saveChanges.Enabled = false;
        try
        {
            await _service.UpdateOrderAsync(selected.OrderId, _datePicker.Value, customer.CustomerId, status.Code, _employee);
            await LoadOrdersAsync();
            MessageBox.Show("Изменения сохранены. Складские остатки пересчитаны.", "Заказы", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex, "Изменение заказа");
        }
        finally
        {
            CopySelectedOrder();
        }
    }

    private void DetailsButton_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not OrderRow selected)
            return;
        using var form = new OrderDetailsForm(selected);
        form.ShowDialog(this);
    }

    private async void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (!_employee.IsAdministrator || _grid.CurrentRow?.DataBoundItem is not OrderRow selected)
            return;

        var answer = MessageBox.Show(
            $"Удалить заказ {selected.OrderNumber}? Его состав будет удалён, складские остатки пересчитаются.",
            "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        _deleteButton.Enabled = false;
        try
        {
            await _service.DeleteOrderAsync(selected.OrderId, _employee);
            await LoadOrdersAsync();
            MessageBox.Show("Заказ удалён. Остатки пересчитаны.", "Заказы", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex, "Удаление заказа");
        }
        finally
        {
            _deleteButton.Enabled = _employee.IsAdministrator;
        }
    }

    private async void RecalculateButton_Click(object? sender, EventArgs e)
    {
        if (!_employee.IsAdministrator)
            return;

        _recalculateButton.Enabled = false;
        try
        {
            await _service.RecalculateStockAsync(_employee);
            MessageBox.Show("Складские остатки пересчитаны.", "Остатки", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex, "Пересчёт остатков");
        }
        finally
        {
            _recalculateButton.Enabled = _employee.IsAdministrator;
        }
    }

    private static void ShowError(Exception ex, string title)
    {
        MessageBox.Show(ex.Message, ex is NpgsqlException ? "Ошибка PostgreSQL" : title,
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
