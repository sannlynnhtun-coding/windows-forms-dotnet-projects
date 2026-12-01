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
}
