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

    public void AddRecord(string name, long valueMinor, int units)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO HardwareItem (ItemId, Sku, Name, Unit, IsWholeUnit, UnitPriceMinor, StockScaled)
                VALUES ($id, $sku, $name, 'unit', 1, $val, $qty * 1000);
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
        cmd.CommandText = "SELECT SaleId, SaleId, 1, TotalMinor, CreatedAtUtc FROM HardwareSale ORDER BY CreatedAtUtc DESC LIMIT 10;";
        var logs = new List<(string, string, int, long, string)>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            logs.Add((reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt64(3), reader.GetString(4)));
        }
        return logs;
    }

    public (bool Success, string Role, string FullName) Authenticate(string username, string password)
    {
        if (username.Equals("owner", StringComparison.OrdinalIgnoreCase) && password == "owner123")
            return (true, "Owner", "Hardware Owner");
        if (username.Equals("staff", StringComparison.OrdinalIgnoreCase) && password == "iron123")
            return (true, "Staff", "Counter Staff");
        return (false, string.Empty, string.Empty);
    }

    public (long SalesCount, long TotalRevenueMinor, int ItemsCount) GetDailySummary()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM HardwareSale),
                (SELECT COALESCE(SUM(TotalMinor), 0) FROM HardwareSale),
                (SELECT COUNT(*) FROM HardwareItem);
            """;
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return (reader.GetInt64(0), reader.GetInt64(1), reader.GetInt32(2));
        return (0, 0, 0);
    }

    public Dictionary<string, string> GetSettings()
    {
        using var connection = Open();
        using (var createCmd = connection.CreateCommand())
        {
            createCmd.CommandText = "CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY, Value TEXT NOT NULL);";
            createCmd.ExecuteNonQuery();
        }
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Key, Value FROM AppSettings;";
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            dict[reader.GetString(0)] = reader.GetString(1);
        return dict;
    }

    public void SaveSetting(string key, string value)
    {
        using var connection = Open();
        using (var createCmd = connection.CreateCommand())
        {
            createCmd.CommandText = "CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY, Value TEXT NOT NULL);";
            createCmd.ExecuteNonQuery();
        }
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT INTO AppSettings (Key, Value) VALUES ($k, $v) ON CONFLICT(Key) DO UPDATE SET Value = $v;";
        var pk = cmd.CreateParameter(); pk.ParameterName = "$k"; pk.Value = key; cmd.Parameters.Add(pk);
        var pv = cmd.CreateParameter(); pv.ParameterName = "$v"; pv.Value = value; cmd.Parameters.Add(pv);
        cmd.ExecuteNonQuery();
    }
}
