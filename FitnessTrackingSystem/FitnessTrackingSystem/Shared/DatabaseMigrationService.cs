namespace FitnessTrackingApp;

internal static class DatabaseMigrationService
{
    public static void EnsureLatestSchema(FitnessDatabase database)
    {
        #region Initialize or upgrade the selected database

        using var connection = database.OpenConnection();

        if (database.UsesMySql)
        {
            EnsureMySqlSchema(connection);

            return;
        }

        using var transaction = connection.BeginTransaction();

        EnsureSqliteSchema(connection, transaction, database.ActivityDate(DateTime.Now));

        transaction.Commit();

        #endregion
    }

    private static void EnsureSqliteSchema(DbConnection connection, DbTransaction transaction, object activityDate)
    {
        #region Create missing tables and upgrade legacy activity dates and goal periods

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                GoalCalories REAL DEFAULT 0,
                GoalPeriod TEXT NOT NULL DEFAULT 'AllTime',
                TotalCaloriesBurned REAL DEFAULT 0
            )
            """,
            transaction: transaction);

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS Activities (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NULL,
                ActivityName TEXT NOT NULL,
                Metric1 REAL NOT NULL,
                Metric2 INTEGER NOT NULL,
                Metric3 INTEGER NOT NULL,
                CaloriesBurned REAL NULL,
                ActivityDate TEXT NULL,
                FOREIGN KEY(UserId) REFERENCES Users(Id)
            )
            """,
            transaction: transaction);

        connection.Execute("CREATE INDEX IF NOT EXISTS UserId ON Activities(UserId)", transaction: transaction);

        EnsureSqliteColumn(connection, transaction, "Users", "GoalPeriod", "TEXT NOT NULL DEFAULT 'AllTime'");

        EnsureSqliteColumn(connection, transaction, "Activities", "ActivityDate", "TEXT NULL");

        connection.Execute(
            "UPDATE Users SET GoalPeriod = 'AllTime' WHERE GoalPeriod IS NULL OR GoalPeriod = ''",
            transaction: transaction);

        connection.Execute(
            "UPDATE Activities SET ActivityDate = @activityDate WHERE ActivityDate IS NULL OR ActivityDate = ''",
            new
            {
                activityDate
            },
            transaction);

        #endregion
    }

    private static void EnsureSqliteColumn(
        DbConnection connection,
        DbTransaction transaction,
        string table,
        string column,
        string definition)
    {
        #region Check the schema before adding a legacy column

        var schema = TursoDatabase.TursoDb.ReadTable(connection, transaction, $"PRAGMA table_info({table})");
        var exists = schema
            .Rows
            .Cast<DataRow>()
            .Any(row => string.Equals(Convert.ToString(row["name"]), column, StringComparison.OrdinalIgnoreCase));

        if (!exists)
            connection.Execute($"ALTER TABLE {table} ADD COLUMN {column} {definition}", transaction: transaction);

        #endregion
    }

    private static void EnsureMySqlSchema(DbConnection connection)
    {
        #region Upgrade the original MySQL database when its tables exist

        if (MySqlTableExists(connection, "Users"))
        {
            EnsureMySqlColumn(connection, "Users", "GoalPeriod", "VARCHAR(20) NOT NULL DEFAULT 'AllTime'");

            connection.Execute("UPDATE Users SET GoalPeriod = 'AllTime' WHERE GoalPeriod IS NULL OR GoalPeriod = ''");
        }

        if (MySqlTableExists(connection, "Activities"))
        {
            EnsureMySqlColumn(connection, "Activities", "ActivityDate", "DATETIME NULL DEFAULT CURRENT_TIMESTAMP");

            connection.Execute(
                "UPDATE Activities SET ActivityDate = @activityDate WHERE ActivityDate IS NULL",
                new
                {
                    activityDate = DateTime.Now
                });
        }

        #endregion
    }

    private static bool MySqlTableExists(DbConnection connection, string table)
    {
        #region Check the selected MySQL database for the table

        return connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table",
            new
            {
                table
            }) > 0;

        #endregion
    }

    private static void EnsureMySqlColumn(DbConnection connection, string table, string column, string definition)
    {
        #region Check the selected MySQL database before adding a column

        const string query = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table AND COLUMN_NAME = @column
            """;
        var count = connection.ExecuteScalar<int>(
            query,
            new
            {
                table,
                column
            });

        if (count == 0)
            connection.Execute($"ALTER TABLE {table} ADD COLUMN {column} {definition}");

        #endregion
    }
}
