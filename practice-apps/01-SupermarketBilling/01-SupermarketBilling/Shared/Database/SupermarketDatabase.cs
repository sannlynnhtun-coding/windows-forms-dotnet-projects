namespace SupermarketBilling.Shared.Database;

public sealed class SupermarketDatabase
{
    private readonly string _databasePath;

    public SupermarketDatabase(string? databasePath = null)
    {
        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "01-SupermarketBilling");
        Directory.CreateDirectory(baseDir);

        _databasePath = databasePath ?? Path.Combine(baseDir, "supermarket.db");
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
                CREATE TABLE IF NOT EXISTS Product (
                    ProductId TEXT PRIMARY KEY,
                    Sku TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    UnitPriceMinor INTEGER NOT NULL,
                    StockQty INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Sale (
                    SaleId TEXT PRIMARY KEY,
                    CreatedAtUtc TEXT NOT NULL,
                    TotalMinor INTEGER NOT NULL,
                    TenderMinor INTEGER NOT NULL,
                    ChangeMinor INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS SaleLine (
                    SaleLineId TEXT PRIMARY KEY,
                    SaleId TEXT NOT NULL,
                    ProductId TEXT NOT NULL,
                    ProductName TEXT NOT NULL,
                    UnitPriceMinor INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    LineTotalMinor INTEGER NOT NULL,
                    FOREIGN KEY (SaleId) REFERENCES Sale(SaleId)
                );
                """;
            cmd.ExecuteNonQuery();
        }

        #endregion

        #region Seed initial sample products when empty

        long count;
        using (var countCmd = connection.CreateCommand())
        {
            countCmd.CommandText = "SELECT COUNT(*) FROM Product;";
            count = Convert.ToInt64(countCmd.ExecuteScalar());
        }

        if (count == 0)
        {
            using var seedCmd = connection.CreateCommand();
            seedCmd.CommandText = """
                INSERT INTO Product (ProductId, Sku, Name, UnitPriceMinor, StockQty)
                VALUES
                    ('p-milk', 'SKU-001', 'Fresh Milk 1L', 250, 20),
                    ('p-bread', 'SKU-002', 'Whole Wheat Bread', 180, 15);
                """;
            seedCmd.ExecuteNonQuery();
        }

        #endregion
    }

    public void AddRecord(string name, long valueMinor, int units)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Product (ProductId, Sku, Name, UnitPriceMinor, StockQty)
                VALUES ($id, $sku, $name, $val, $qty);
            """;
        var pId = cmd.CreateParameter(); pId.ParameterName = "$id"; pId.Value = "rec-" + Guid.NewGuid().ToString("N")[..6]; cmd.Parameters.Add(pId);
            var pSku = cmd.CreateParameter();
            pSku.ParameterName = "$sku";
            pSku.Value = "SKU-" + Guid.NewGuid().ToString("N")[..4].ToUpperInvariant();
            cmd.Parameters.Add(pSku);
        var pName = cmd.CreateParameter(); pName.ParameterName = "$name"; pName.Value = name; cmd.Parameters.Add(pName);
        var pVal = cmd.CreateParameter(); pVal.ParameterName = "$val"; pVal.Value = valueMinor; cmd.Parameters.Add(pVal);
        var pQty = cmd.CreateParameter(); pQty.ParameterName = "$qty"; pQty.Value = units; cmd.Parameters.Add(pQty);
        cmd.ExecuteNonQuery();
    }

    public IReadOnlyList<(string LogId, string RecordId, int Units, long TotalMinor, string CreatedAtUtc)> GetRecentLogs()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT SaleId, SaleId, 1, TotalMinor, CreatedAtUtc FROM Sale ORDER BY CreatedAtUtc DESC LIMIT 10;";
        var logs = new List<(string, string, int, long, string)>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            logs.Add((reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt64(3), reader.GetString(4)));
        }
        return logs;
    }
}
