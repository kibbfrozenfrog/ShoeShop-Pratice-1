using System.Drawing;

namespace ShoeOrderApp.Models;

public sealed record Employee(long EmployeeId, string Login, string FullName, string Role)
{
    public bool IsAdministrator => Role == "Administrator";
}

public sealed record CategoryOption(long? CategoryId, string CategoryName);

public sealed record CustomerOption(long CustomerId, string FullName, string Phone, string Email);

public sealed record OrderStatusOption(string Code, string DisplayName);

public sealed class CatalogItem
{
    public long ProductId { get; init; }
    public string Article { get; init; } = "";
    public string ProductName { get; init; } = "";
    public string CategoryName { get; init; } = "";
    public decimal BasePrice { get; init; }
    public decimal DisplayPrice { get; init; }
    public bool HasDiscount { get; init; }
    public int Quantity { get; init; }
    public string? ImagePath { get; init; }
    public string Brand { get; init; } = "";
    public string Description { get; init; } = "";
    public Image Photo { get; set; } = ImageFactory.CreatePlaceholder();
}

public sealed record SizeOption(long ProductSizeId, string SizeValue, int StockQuantity);

public sealed class CartLine
{
    public long ProductSizeId { get; init; }
    public string ProductName { get; init; } = "";
    public string SizeValue { get; init; } = "";
    public decimal UnitPrice { get; init; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public sealed record OrderRow(
    long OrderId,
    string OrderNumber,
    DateTime OrderDate,
    long CustomerId,
    string CustomerName,
    string Status,
    decimal Total,
    string EmployeeName)
{
    public string StatusText => Status switch
    {
        "New" => "Новый",
        "Completed" => "Завершён",
        "Cancelled" => "Отменён",
        _ => Status
    };
}

public sealed record OrderDetailRow(
    string Article,
    string ProductName,
    string SizeValue,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

internal static class ImageFactory
{
    public static Image CreatePlaceholder()
    {
        var bitmap = new Bitmap(120, 90);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.Gainsboro);
        using var pen = new Pen(Color.DarkGray, 2);
        graphics.DrawRectangle(pen, 8, 8, 104, 74);
        using var font = new Font("Arial", 9, FontStyle.Regular);
        using var brush = new SolidBrush(Color.DimGray);
        const string text = "Нет фото";
        var size = graphics.MeasureString(text, font);
        graphics.DrawString(text, font, brush, (120 - size.Width) / 2, (90 - size.Height) / 2);
        return bitmap;
    }

    public static Image LoadOrPlaceholder(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return CreatePlaceholder();

        try
        {
            var fullPath = Path.IsPathRooted(path)
                ? path
                : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, path));
            if (!File.Exists(fullPath))
                return CreatePlaceholder();

            using var source = Image.FromFile(fullPath);
            return new Bitmap(source);
        }
        catch (Exception) when (path.Length > 0)
        {
            return CreatePlaceholder();
        }
    }
}
