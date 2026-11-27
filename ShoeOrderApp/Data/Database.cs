using System.Text.Json;
using Npgsql;

namespace ShoeOrderApp.Data;

internal static class Database
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_connectionString))
                return _connectionString;

            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
                throw new FileNotFoundException("Не найден appsettings.json рядом с приложением.", path);

            using var document = JsonDocument.Parse(File.ReadAllText(path));
            _connectionString = document.RootElement.GetProperty("ConnectionString").GetString();
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("ConnectionString в appsettings.json не задана.");

            return _connectionString;
        }
    }

    public static async Task<NpgsqlConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(ConnectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
