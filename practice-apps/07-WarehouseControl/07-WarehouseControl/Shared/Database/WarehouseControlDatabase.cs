namespace WarehouseControl.Shared.Database;

public sealed class WarehouseControlDatabase
{
    private readonly string _databasePath;

    private readonly Lock _schemaLock = new();

    private bool _schemaReady;

    public WarehouseControlDatabase(string? databasePath = null)
    {
        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "07-WarehouseControl");

        _databasePath = Path.GetFullPath(databasePath ?? Path.Combine(baseDir, "warehousecontrol.db"));

        Directory.CreateDirectory(Path.GetDirectoryName(_databasePath)!);
    }

    public string DatabasePath => _databasePath;

    public SqliteConnection Open()
    {
        var connectionString = TursoDb.BuildConnectionString(
            _databasePath,
            null,
            null,
            "Turso auth token is required for remote sync.",
            pooling: false,
            foreignKeys: true);
        var connection = TursoDb.OpenConnection(connectionString);

        try
        {
            lock (_schemaLock)
            {
                if (!_schemaReady)
                {
                    EnsureSchema(connection);

                    DocklineSchema.Ensure(connection);

                    _schemaReady = true;
                }
            }

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }
    }

    internal static SqliteTransaction BeginWarehouseWrite(SqliteConnection connection)
    {
        #region Retry contention before a transaction has started

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return connection.BeginTransaction();
            }
            catch (SqliteException error) when (attempt <= 4 && IsWriteBusy(error))
            {
                Thread.Sleep(20 * attempt);
            }
        }

        #endregion
    }

    private static bool IsWriteBusy(SqliteException error) => error.SqliteErrorCode is 5 or 6
        || (error.SqliteErrorCode == 1
            && error.Message.Contains(
            "database is locked",
            StringComparison.OrdinalIgnoreCase));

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
                """;

            cmd.ExecuteNonQuery();
        }

        #endregion

        #region Seed initial sample records when empty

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
                INSERT OR IGNORE INTO PracticeItem (ItemId, Name, UnitPriceMinor, Quantity)
                VALUES
                    ('item-01', 'Warehouse Stock Control System Sample A', 250, 25),
                    ('item-02', 'Warehouse Stock Control System Sample B', 400, 15);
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

        var pId = cmd.CreateParameter();
        pId.ParameterName = "$id";
        pId.Value = "rec-" + Guid.NewGuid().ToString("N")[..6];

        cmd.Parameters.Add(
            pId);

        var pName = cmd.CreateParameter();
        pName.ParameterName = "$name";
        pName.Value = name;

        cmd.Parameters.Add(pName);

        var pVal = cmd.CreateParameter();
        pVal.ParameterName = "$val";
        pVal.Value = valueMinor;

        cmd.Parameters.Add(pVal);

        var pQty = cmd.CreateParameter();
        pQty.ParameterName = "$qty";
        pQty.Value = units;

        cmd.Parameters.Add(pQty);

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
            logs.Add(
                (reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt64(3), reader.GetString(
                4)));
        }

        return logs;
    }

    public (bool Success, string Role, string FullName) Authenticate(string username, string password)
    {
        if (username.Equals("manager", StringComparison.OrdinalIgnoreCase) && password == "manager123")
            return (true, "Manager", "Warehouse Manager");

        if (username.Equals("keeper", StringComparison.OrdinalIgnoreCase) && password == "wms123")
            return (true, "Storekeeper", "Warehouse Keeper");

        return (false, string.Empty, string.Empty);
    }

    public (long MovementsCount, long TotalValueMinor, int SkusCount) GetDailySummary()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM PracticeOperation),
                (SELECT COALESCE(SUM(TotalMinor), 0) FROM PracticeOperation),
                (SELECT COUNT(*) FROM PracticeItem);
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

        var pk = cmd.CreateParameter();
        pk.ParameterName = "$k";
        pk.Value = key;

        cmd.Parameters.Add(pk);

        var pv = cmd.CreateParameter();
        pv.ParameterName = "$v";
        pv.Value = value;

        cmd.Parameters.Add(pv);

        cmd.ExecuteNonQuery();
    }
}
