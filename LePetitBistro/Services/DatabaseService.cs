using Microsoft.Data.Sqlite;

namespace LePetitBistro.Services;

public class DatabaseService
{
    private readonly string _connectionString =
        "Data Source=LePetitBistro.db";

    public void InitializeDatabase()
    {
        using var connection =
            new SqliteConnection(_connectionString);

        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText =
        """
        CREATE TABLE IF NOT EXISTS Orders(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            OrderNumber TEXT,
            Date TEXT,
            Total INTEGER,
            PaymentMethod TEXT
        );

        CREATE TABLE IF NOT EXISTS OrderItems(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            OrderNumber TEXT,
            ProductName TEXT,
            Quantity INTEGER,
            Price INTEGER
        );
        """;

        command.ExecuteNonQuery();
    }
}