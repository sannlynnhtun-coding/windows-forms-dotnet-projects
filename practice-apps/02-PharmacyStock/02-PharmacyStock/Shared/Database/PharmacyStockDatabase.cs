namespace PharmacyStock.Shared.Database;

public sealed class PharmacyStockDatabase
{
    private readonly string _databasePath;

    public PharmacyStockDatabase(string? databasePath = null)
    {
        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "02-PharmacyStock");
        Directory.CreateDirectory(baseDir);

        _databasePath = databasePath ?? Path.Combine(baseDir, "pharmacystock.db");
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
                CREATE TABLE IF NOT EXISTS PracticeItem (
                    ItemId TEXT PRIMARY KEY,
                    Name TEXT NOT NULL,
                    UnitPriceMinor INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS PracticeOperation (
                    OperationId TEXT PRIMARY KEY,
                    ItemId TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    TotalMinor INTEGER NOT NULL,
                    CreatedAtUtc TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Medicines (
                    MedicineId TEXT PRIMARY KEY,
                    Name TEXT NOT NULL,
                    GenericName TEXT,
                    Category TEXT
                );

                CREATE TABLE IF NOT EXISTS MedicineBatches (
                    BatchId TEXT PRIMARY KEY,
                    MedicineId TEXT NOT NULL,
                    BatchNo TEXT NOT NULL,
                    ExpiryDate TEXT NOT NULL,
                    SalePriceMinor INTEGER NOT NULL,
                    StockQty INTEGER NOT NULL,
                    FOREIGN KEY (MedicineId) REFERENCES Medicines(MedicineId)
                );

                CREATE INDEX IF NOT EXISTS IX_MedicineBatches_Medicine_Expiry
                    ON MedicineBatches(MedicineId, ExpiryDate);
                """;
            cmd.ExecuteNonQuery();
        }

        #endregion

        #region Seed initial sample records and FEFO batches when empty

        long medCount;
        using (var mc = connection.CreateCommand())
        {
            mc.CommandText = "SELECT COUNT(*) FROM Medicines;";
            medCount = Convert.ToInt64(mc.ExecuteScalar());
        }

        if (medCount == 0)
        {
            using var seedMed = connection.CreateCommand();
            seedMed.CommandText = """
                INSERT INTO Medicines (MedicineId, Name, GenericName, Category)
                VALUES
                    ('item-01', 'Amoxicillin 500mg', 'Amoxicillin', 'Capsule'),
                    ('item-02', 'Paracetamol 500mg', 'Acetaminophen', 'Tablet');

                INSERT INTO MedicineBatches (BatchId, MedicineId, BatchNo, ExpiryDate, SalePriceMinor, StockQty)
                VALUES
                    ('b-01-exp', 'item-01', 'B-EXP-01', '2020-01-01', 250, 10),
                    ('b-01-ok',  'item-01', 'B-OK-02',  '2028-12-31', 250, 20),
                    ('b-02-ok',  'item-02', 'B-OK-03',  '2028-06-30', 100, 15);
                """;
            seedMed.ExecuteNonQuery();
        }

        long count;
        using (var countCmd = connection.CreateCommand())
        {
            countCmd.CommandText = "SELECT COUNT(*) FROM PracticeItem;";
            count = Convert.ToInt64(countCmd.ExecuteScalar());
        }

        if (count == 0)
        {
            using var seedCmd = connection.CreateCommand();
            seedCmd.CommandText = """
                INSERT INTO PracticeItem (ItemId, Name, UnitPriceMinor, Quantity)
                VALUES
                    ('item-01', 'Pharmacy & Medical Store Management Sample A', 250, 25),
                    ('item-02', 'Pharmacy & Medical Store Management Sample B', 400, 15);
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
            INSERT INTO PracticeItem (ItemId, Name, UnitPriceMinor, Quantity)
                VALUES ($id, $name, $val, $qty);
            """;
        var pId = cmd.CreateParameter(); pId.ParameterName = "$id"; pId.Value = "rec-" + Guid.NewGuid().ToString("N")[..6]; cmd.Parameters.Add(pId);
        var pName = cmd.CreateParameter(); pName.ParameterName = "$name"; pName.Value = name; cmd.Parameters.Add(pName);
        var pVal = cmd.CreateParameter(); pVal.ParameterName = "$val"; pVal.Value = valueMinor; cmd.Parameters.Add(pVal);
        var pQty = cmd.CreateParameter(); pQty.ParameterName = "$qty"; pQty.Value = units; cmd.Parameters.Add(pQty);
        cmd.ExecuteNonQuery();
    }

    public IReadOnlyList<(string LogId, string RecordId, int Units, long TotalMinor, string CreatedAtUtc)> GetRecentLogs()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT OperationId, ItemId, Quantity, TotalMinor, CreatedAtUtc FROM PracticeOperation ORDER BY CreatedAtUtc DESC LIMIT 10;";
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
        if (username.Equals("manager", StringComparison.OrdinalIgnoreCase) && password == "manager123")
            return (true, "Manager", "Pharmacy Manager");
        if (username.Equals("pharmacist", StringComparison.OrdinalIgnoreCase) && password == "pharma123")
            return (true, "Pharmacist", "Lead Pharmacist");
        return (false, string.Empty, string.Empty);
    }

    public (long SalesCount, long TotalRevenueMinor, int LowStockCount) GetDailySummary()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM PracticeOperation),
                (SELECT COALESCE(SUM(TotalMinor), 0) FROM PracticeOperation),
                (SELECT COUNT(*) FROM PracticeItem WHERE Quantity <= 5);
            """;
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return (reader.GetInt64(0), reader.GetInt64(1), reader.GetInt32(2));
        return (0, 0, 0);
    }

    public (bool Success, string ErrorCode, string ErrorReason, long TotalMinor) DispenseFefo(
        IDbConnection connection,
        IDbTransaction transaction,
        string medicineId,
        int quantity)
    {
        using var batchCmd = connection.CreateCommand();
        batchCmd.Transaction = transaction;
        batchCmd.CommandText = """
            SELECT BatchId, SalePriceMinor, StockQty
            FROM MedicineBatches
            WHERE MedicineId = $mid
              AND date(ExpiryDate) >= date('now')
              AND StockQty > 0
            ORDER BY ExpiryDate ASC, BatchId ASC;
            """;
        var pMid = batchCmd.CreateParameter();
        pMid.ParameterName = "$mid";
        pMid.Value = medicineId;
        batchCmd.Parameters.Add(pMid);

        var allocations = new List<(string BatchId, int Take, long PriceMinor)>();
        var remaining = quantity;
        using (var reader = batchCmd.ExecuteReader())
        {
            while (reader.Read() && remaining > 0)
            {
                var batchId = reader.GetString(0);
                var price = reader.GetInt64(1);
                var stock = reader.GetInt32(2);
                var take = Math.Min(stock, remaining);
                allocations.Add((batchId, take, price));
                remaining -= take;
            }
        }

        if (remaining > 0)
            return (false, "INSUFFICIENT_NON_EXPIRED_STOCK", "Insufficient non-expired batch stock for this medicine.", 0);

        long totalMinor = 0;
        foreach (var (batchId, take, price) in allocations)
        {
            totalMinor += price * take;
            using var upd = connection.CreateCommand();
            upd.Transaction = transaction;
            upd.CommandText = "UPDATE MedicineBatches SET StockQty = StockQty - $take WHERE BatchId = $bid;";
            var pTake = upd.CreateParameter(); pTake.ParameterName = "$take"; pTake.Value = take; upd.Parameters.Add(pTake);
            var pBid = upd.CreateParameter(); pBid.ParameterName = "$bid"; pBid.Value = batchId; upd.Parameters.Add(pBid);
            upd.ExecuteNonQuery();
        }

        return (true, string.Empty, string.Empty, totalMinor);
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
