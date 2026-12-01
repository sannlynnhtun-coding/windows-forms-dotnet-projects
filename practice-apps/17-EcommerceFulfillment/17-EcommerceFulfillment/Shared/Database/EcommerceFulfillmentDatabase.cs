namespace EcommerceFulfillment.Shared.Database;

public sealed class EcommerceFulfillmentDatabase
{
    private readonly string _databasePath;

    public EcommerceFulfillmentDatabase(string? databasePath = null)
    {
        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "17-EcommerceFulfillment");
        Directory.CreateDirectory(baseDir);

        _databasePath = databasePath ?? Path.Combine(baseDir, "ecommercefulfillment.db");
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
                INSERT INTO PracticeItem (ItemId, Name, UnitPriceMinor, Quantity)
                VALUES
                    ('item-01', 'E-Commerce Order Fulfillment Desktop App Sample A', 250, 25),
                    ('item-02', 'E-Commerce Order Fulfillment Desktop App Sample B', 400, 15);
                """;
            seedCmd.ExecuteNonQuery();
        }

        #endregion
    }
}
