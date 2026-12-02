namespace CustomerRelationshipManagement.Shared.Database;

public sealed class CustomerRelationshipManagementDatabase
{
    private readonly string _databasePath;

    public CustomerRelationshipManagementDatabase(string? databasePath = null)
    {
        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "68-CustomerRelationshipManagement");
        Directory.CreateDirectory(baseDir);

        _databasePath = databasePath ?? Path.Combine(baseDir, "customerrelationshipmanagement.db");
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
                CREATE TABLE IF NOT EXISTS PracticeRecord (
                    RecordId TEXT PRIMARY KEY,
                    Name TEXT NOT NULL,
                    ValueMinor INTEGER NOT NULL,
                    Units INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS PracticeActionLog (
                    LogId TEXT PRIMARY KEY,
                    RecordId TEXT NOT NULL,
                    Units INTEGER NOT NULL,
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
            countCmd.CommandText = "SELECT COUNT(*) FROM PracticeRecord;";
            count = Convert.ToInt64(countCmd.ExecuteScalar());
        }

        if (count == 0)
        {
            using var seedCmd = connection.CreateCommand();
            seedCmd.CommandText = """
                INSERT INTO PracticeRecord (RecordId, Name, ValueMinor, Units)
                VALUES
                    ('rec-01', 'Customer Relationship Management (CRM) Sample A', 100, 20),
                    ('rec-02', 'Customer Relationship Management (CRM) Sample B', 250, 10);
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
            INSERT INTO PracticeRecord (RecordId, Name, ValueMinor, Units)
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
        cmd.CommandText = "SELECT LogId, RecordId, Units, TotalMinor, CreatedAtUtc FROM PracticeActionLog ORDER BY CreatedAtUtc DESC LIMIT 10;";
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
            return (true, "Manager", "Operations Manager");
        if (username.Equals("staff", StringComparison.OrdinalIgnoreCase) && password == "pass123")
            return (true, "Staff", "Staff Operator");
        return (false, string.Empty, string.Empty);
    }

    public (long OpsCount, long TotalValueMinor, int RecordsCount) GetDailySummary()
    {
        using var connection = Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM PracticeActionLog),
                (SELECT COALESCE(SUM(TotalMinor), 0) FROM PracticeActionLog),
                (SELECT COUNT(*) FROM PracticeRecord);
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
