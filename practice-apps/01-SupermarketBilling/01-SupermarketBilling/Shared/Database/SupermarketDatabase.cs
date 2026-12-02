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
        #region Create Grok PRD tables if missing

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                CREATE TABLE IF NOT EXISTS Users (
                    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT UNIQUE NOT NULL,
                    PasswordHash TEXT NOT NULL,
                    Role TEXT NOT NULL CHECK(Role IN ('Cashier','Manager')),
                    FullName TEXT,
                    IsActive INTEGER DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Categories (
                    CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
                    CategoryName TEXT UNIQUE NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Product (
                    ProductId TEXT PRIMARY KEY,
                    Sku TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    UnitPriceMinor INTEGER NOT NULL,
                    StockQty INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Customers (
                    CustomerId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT,
                    Phone TEXT UNIQUE,
                    Address TEXT
                );

                CREATE TABLE IF NOT EXISTS Sale (
                    SaleId TEXT PRIMARY KEY,
                    CreatedAtUtc TEXT NOT NULL,
                    TotalMinor INTEGER NOT NULL,
                    TenderMinor INTEGER NOT NULL,
                    ChangeMinor INTEGER NOT NULL,
                    PaymentMethod TEXT DEFAULT 'Cash',
                    Username TEXT DEFAULT 'cashier'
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

                CREATE TABLE IF NOT EXISTS Settings (
                    Key TEXT PRIMARY KEY,
                    Value TEXT
                );
                """;
            cmd.ExecuteNonQuery();
        }

        #endregion

        #region Seed initial users, categories, products, and settings

        long userCount;
        using (var uc = connection.CreateCommand())
        {
            uc.CommandText = "SELECT COUNT(*) FROM Users;";
            userCount = Convert.ToInt64(uc.ExecuteScalar());
        }

        if (userCount == 0)
        {
            using var seedUsers = connection.CreateCommand();
            seedUsers.CommandText = """
                INSERT INTO Users (Username, PasswordHash, Role, FullName, IsActive)
                VALUES
                    ('manager', 'manager123', 'Manager', 'Store Manager', 1),
                    ('cashier', 'cashier123', 'Cashier', 'Front Cashier', 1);

                INSERT OR IGNORE INTO Categories (CategoryName)
                VALUES ('Dairy'), ('Bakery'), ('Beverages');

                INSERT OR IGNORE INTO Settings (Key, Value)
                VALUES ('StoreName', 'Supermarket POS MVP'), ('DefaultTaxRate', '0');
                """;
            seedUsers.ExecuteNonQuery();
        }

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
                    ('p-bread', 'SKU-002', 'Whole Wheat Bread', 180, 15),
                    ('p-water', 'SKU-003', 'Mineral Water 500ml', 100, 40);
                """;
            seedCmd.ExecuteNonQuery();
        }

        #endregion
    }

    public (bool Success, string Role, string FullName) Authenticate(string username, string password)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Role, FullName FROM Users WHERE Username = $u AND PasswordHash = $p AND IsActive = 1;";
        var pu = cmd.CreateParameter(); pu.ParameterName = "$u"; pu.Value = username; cmd.Parameters.Add(pu);
        var pp = cmd.CreateParameter(); pp.ParameterName = "$p"; pp.Value = password; cmd.Parameters.Add(pp);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return (true, reader.GetString(0), reader.IsDBNull(1) ? username : reader.GetString(1));
        return (false, string.Empty, string.Empty);
    }

    public void AddRecord(string name, long valueMinor, int units, string? sku = null)
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Product (ProductId, Sku, Name, UnitPriceMinor, StockQty)
            VALUES ($id, $sku, $name, $val, $qty);
            """;
        var pId = cmd.CreateParameter(); pId.ParameterName = "$id"; pId.Value = "rec-" + Guid.NewGuid().ToString("N")[..6]; cmd.Parameters.Add(pId);
        var pSku = cmd.CreateParameter(); pSku.ParameterName = "$sku"; pSku.Value = sku.IsNullOrEmpty() ? "SKU-" + Guid.NewGuid().ToString("N")[..4].ToUpperInvariant() : sku; cmd.Parameters.Add(pSku);
        var pName = cmd.CreateParameter(); pName.ParameterName = "$name"; pName.Value = name; cmd.Parameters.Add(pName);
        var pVal = cmd.CreateParameter(); pVal.ParameterName = "$val"; pVal.Value = valueMinor; cmd.Parameters.Add(pVal);
        var pQty = cmd.CreateParameter(); pQty.ParameterName = "$qty"; pQty.Value = units; cmd.Parameters.Add(pQty);
        cmd.ExecuteNonQuery();
    }

    public IReadOnlyList<(string LogId, string RecordId, int Units, long TotalMinor, string CreatedAtUtc)> GetRecentLogs()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT SaleId, SaleId, 1, TotalMinor, CreatedAtUtc FROM Sale ORDER BY CreatedAtUtc DESC LIMIT 20;";
        var logs = new List<(string, string, int, long, string)>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            logs.Add((reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt64(3), reader.GetString(4)));
        return logs;
    }

    public (long SalesCount, long TotalRevenueMinor, int LowStockCount) GetDailySummary()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM Sale),
                (SELECT COALESCE(SUM(TotalMinor), 0) FROM Sale),
                (SELECT COUNT(*) FROM Product WHERE StockQty <= 5);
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
