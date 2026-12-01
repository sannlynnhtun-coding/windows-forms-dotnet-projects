namespace HardwareBilling.Shared.Database;

public sealed class HardwareDatabase
{
    private readonly string _databasePath;

    public HardwareDatabase(string? databasePath = null)
    {
        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "10-HardwareBilling");
        Directory.CreateDirectory(baseDir);

        _databasePath = databasePath ?? Path.Combine(baseDir, "hardware.db");
    }

    public string DatabasePath => _databasePath;

    public IDbConnection Open()
    {
        var connectionString = TursoDb.BuildConnectionString(
            _databasePath,
            null,
            null,
            "Turso auth token is required for remote sync.");
        var connection = TursoDb.CreateConnection(connectionString);
        connection.Open();
        EnsureSchema(connection);
        return connection;
    }

    private static void EnsureSchema(IDbConnection connection)
    {
        #region Create tables if missing

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                CREATE TABLE IF NOT EXISTS HardwareItem (
                    ItemId TEXT PRIMARY KEY,
                    Sku TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    Unit TEXT NOT NULL,
                    IsWholeUnit INTEGER NOT NULL,
                    UnitPriceMinor INTEGER NOT NULL,
                    StockScaled INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS HardwareSale (
                    SaleId TEXT PRIMARY KEY,
                    CreatedAtUtc TEXT NOT NULL,
                    TotalMinor INTEGER NOT NULL,
                    TenderMinor INTEGER NOT NULL,
                    ChangeMinor INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS HardwareSaleLine (
                    SaleLineId TEXT PRIMARY KEY,
                    SaleId TEXT NOT NULL,
                    ItemId TEXT NOT NULL,
                    ItemName TEXT NOT NULL,
                    Unit TEXT NOT NULL,
                    UnitPriceMinor INTEGER NOT NULL,
                    QuantityScaled INTEGER NOT NULL,
                    LineTotalMinor INTEGER NOT NULL,
                    FOREIGN KEY (SaleId) REFERENCES HardwareSale(SaleId)
                );
                """;
            cmd.ExecuteNonQuery();
        }

        #endregion

        #region Seed two items with different units when empty

        long count;
        using (var countCmd = connection.CreateCommand())
        {
            countCmd.CommandText = "SELECT COUNT(*) FROM HardwareItem;";
            count = Convert.ToInt64(countCmd.ExecuteScalar());
        }

        if (count == 0)
        {
            using var seedCmd = connection.CreateCommand();
            seedCmd.CommandText = """
                INSERT INTO HardwareItem (ItemId, Sku, Name, Unit, IsWholeUnit, UnitPriceMinor, StockScaled)
                VALUES
                    ('hw-cement', 'HW-001', 'Portland Cement 50kg', 'bag', 1, 850, 40000),
                    ('hw-wire', 'HW-002', 'Copper Electrical Wire', 'meter', 0, 120, 100000);
                """;
            seedCmd.ExecuteNonQuery();
        }

        #endregion
    }
}
