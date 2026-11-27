using Npgsql;
using ShoeOrderApp.Data;
using ShoeOrderApp.Models;

namespace ShoeOrderApp.Forms;

internal sealed class OrderDetailsForm : Form
{
    private readonly OrderRow _order;
    private readonly StoreRepository _repository = new();
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false
    };
    private readonly Label _summary = new() { Dock = DockStyle.Top, Height = 76, Padding = new Padding(14), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

    public OrderDetailsForm(OrderRow order)
    {
        _order = order;
        Text = $"Состав заказа {_order.OrderNumber}";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(900, 500);
        ConfigureGrid();
        var back = new Button { Text = "Назад", AutoSize = true, Dock = DockStyle.Bottom, Height = 42 };
        back.Click += (_, _) => Close();
        Controls.Add(_grid);
        Controls.Add(back);
        Controls.Add(_summary);
        Shown += async (_, _) => await LoadDetailsAsync();
    }

    private void ConfigureGrid()
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Артикул", DataPropertyName = nameof(OrderDetailRow.Article), Width = 120 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Наименование", DataPropertyName = nameof(OrderDetailRow.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 190 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Размер", DataPropertyName = nameof(OrderDetailRow.SizeValue), Width = 85 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Количество", DataPropertyName = nameof(OrderDetailRow.Quantity), Width = 105 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена, руб.", DataPropertyName = nameof(OrderDetailRow.UnitPrice), Width = 120, DefaultCellStyle = { Format = "N2" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма, руб.", DataPropertyName = nameof(OrderDetailRow.LineTotal), Width = 130, DefaultCellStyle = { Format = "N2" } });
    }

    private async Task LoadDetailsAsync()
    {
        try
        {
            var rows = await _repository.GetOrderItemsAsync(_order.OrderId);
            _grid.DataSource = rows;
            _summary.Text = $"Заказ: {_order.OrderNumber}\nПокупатель: {_order.CustomerName}    Дата: {_order.OrderDate:dd.MM.yyyy HH:mm}\nСумма: {rows.Sum(x => x.LineTotal):N2} руб.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, ex is NpgsqlException ? "Ошибка PostgreSQL" : "Состав заказа",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
