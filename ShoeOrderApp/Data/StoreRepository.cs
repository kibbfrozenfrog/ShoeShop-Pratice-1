using Npgsql;
using NpgsqlTypes;
using ShoeOrderApp.Models;

namespace ShoeOrderApp.Data;

internal sealed class StoreRepository
{
    public async Task<Employee?> FindEmployeeByLoginAsync(string login)
    {
        const string sql = @"
SELECT employee_id, login,
       concat_ws(' ', last_name, first_name, middle_name) AS full_name,
       role
FROM employees
WHERE lower(login) = lower(@login) AND is_active = TRUE;";

        await using var connection = await Database.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add("login", NpgsqlDbType.Varchar).Value = login.Trim();
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        return new Employee(reader.GetInt64(0), reader.GetString(1), reader.GetString(2), reader.GetString(3));
    }

    public async Task<List<CategoryOption>> GetCategoriesAsync()
    {
        const string sql = "SELECT category_id, category_name FROM categories ORDER BY category_name;";
        var result = new List<CategoryOption> { new(null, "Все категории") };
        await using var connection = await Database.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            result.Add(new CategoryOption(reader.GetInt64(0), reader.GetString(1)));
        return result;
    }

    public async Task<List<CustomerOption>> GetCustomersAsync()
    {
        const string sql = @"
SELECT customer_id, full_name, phone, email
FROM customers
ORDER BY full_name;";
        var result = new List<CustomerOption>();
        await using var connection = await Database.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new CustomerOption(
                reader.GetInt64(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
        }
        return result;
    }

    public async Task<List<CatalogItem>> GetCatalogAsync(string search, long? categoryId, string sort)
    {
        const string sql = @"
SELECT product_id, article, product_name, category_name, base_price,
       display_price, has_discount, quantity, image_path, brand, description
FROM v_catalog
WHERE (@search = '' OR product_name ILIKE '%' || @search || '%')
  AND (@category_id IS NULL OR category_id = @category_id)
ORDER BY
  CASE WHEN @sort = 'asc' THEN display_price END ASC,
  CASE WHEN @sort = 'desc' THEN display_price END DESC,
  product_name;";

        var result = new List<CatalogItem>();
        await using var connection = await Database.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add("search", NpgsqlDbType.Varchar).Value = search.Trim();
        command.Parameters.Add("category_id", NpgsqlDbType.Bigint).Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;
        command.Parameters.Add("sort", NpgsqlDbType.Varchar).Value = sort;
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var item = new CatalogItem
            {
                ProductId = reader.GetInt64(0),
                Article = reader.GetString(1),
                ProductName = reader.GetString(2),
                CategoryName = reader.GetString(3),
                BasePrice = reader.GetDecimal(4),
                DisplayPrice = reader.GetDecimal(5),
                HasDiscount = reader.GetBoolean(6),
                Quantity = reader.GetInt32(7),
                ImagePath = reader.IsDBNull(8) ? null : reader.GetString(8),
                Brand = reader.GetString(9),
                Description = reader.GetString(10)
            };
            item.Photo = ImageFactory.LoadOrPlaceholder(item.ImagePath);
            result.Add(item);
        }
        return result;
    }

    public async Task<List<SizeOption>> GetSizesAsync(long productId)
    {
        const string sql = @"
SELECT ps.product_size_id, s.size_value, ps.stock_quantity
FROM product_sizes ps
JOIN sizes s ON s.size_id = ps.size_id
WHERE ps.product_id = @product_id
ORDER BY s.size_value::INTEGER;";
        var result = new List<SizeOption>();
        await using var connection = await Database.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add("product_id", NpgsqlDbType.Bigint).Value = productId;
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            result.Add(new SizeOption(reader.GetInt64(0), reader.GetString(1), reader.GetInt32(2)));
        return result;
    }

    public async Task<List<OrderRow>> GetOrdersAsync(Employee employee)
    {
        const string sql = @"
SELECT o.order_id, o.order_number, o.order_date, c.customer_id, c.full_name, o.status,
       COALESCE(SUM(oi.quantity * oi.unit_price), 0)::numeric(12,2) AS total,
       concat_ws(' ', e.last_name, e.first_name, e.middle_name) AS employee_name
FROM orders o
JOIN customers c ON c.customer_id = o.customer_id
JOIN employees e ON e.employee_id = o.created_by
LEFT JOIN order_items oi ON oi.order_id = o.order_id
WHERE (@is_admin = TRUE OR o.created_by = @employee_id)
GROUP BY o.order_id, c.customer_id, c.full_name, e.last_name, e.first_name, e.middle_name
ORDER BY o.order_date DESC, o.order_id DESC;";
        var result = new List<OrderRow>();
        await using var connection = await Database.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add("is_admin", NpgsqlDbType.Boolean).Value = employee.IsAdministrator;
        command.Parameters.Add("employee_id", NpgsqlDbType.Bigint).Value = employee.EmployeeId;
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OrderRow(
                reader.GetInt64(0), reader.GetString(1), reader.GetDateTime(2),
                reader.GetInt64(3), reader.GetString(4), reader.GetString(5),
                reader.GetDecimal(6), reader.GetString(7)));
        }
        return result;
    }

    public async Task<List<OrderDetailRow>> GetOrderItemsAsync(long orderId)
    {
        const string sql = @"
SELECT p.article, p.product_name, s.size_value, oi.quantity, oi.unit_price,
       (oi.quantity * oi.unit_price)::numeric(12,2) AS line_total
FROM order_items oi
JOIN product_sizes ps ON ps.product_size_id = oi.product_size_id
JOIN products p ON p.product_id = ps.product_id
JOIN sizes s ON s.size_id = ps.size_id
WHERE oi.order_id = @order_id
ORDER BY p.product_name, s.size_value::INTEGER;";
        var result = new List<OrderDetailRow>();
        await using var connection = await Database.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add("order_id", NpgsqlDbType.Bigint).Value = orderId;
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OrderDetailRow(
                reader.GetString(0), reader.GetString(1), reader.GetString(2),
                reader.GetInt32(3), reader.GetDecimal(4), reader.GetDecimal(5)));
        }
        return result;
    }
}
