namespace FitnessTrackingApp.Shared;

internal sealed class FitnessDatabase
{
    private readonly string provider;

    private readonly string connectionString;

    public FitnessDatabase(string provider, string connectionString)
    {
        this.provider = provider;
        this.connectionString = connectionString;
    }

    public bool UsesMySql => provider.Equals("MySQL", StringComparison.OrdinalIgnoreCase);

    public DbConnection OpenConnection()
    {
        #region Open a connection for the selected storage provider

        if (!UsesMySql)
            return TursoDatabase.TursoDb.OpenConnection(connectionString);

        var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

        try
        {
            connection.Open();

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }

        #endregion
    }

    public object ActivityDate(DateTime date)
    {
        return UsesMySql
            ? date
            : date.ToString("yyyy-MM-dd HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture);
    }

    public static FitnessDatabase FromConfiguration()
    {
        #region Resolve the application-owned database settings

        var settings = ConfigurationManager.AppSettings;
        var provider = settings["DatabaseProvider"] ?? "SQLite";

        if (provider.Equals("MySQL", StringComparison.OrdinalIgnoreCase))
        {
            var mysql = Environment.GetEnvironmentVariable("FITNESS_TRACKING_MYSQL_CONNECTION")
                ?? settings["MySqlConnectionString"];

            if (string.IsNullOrWhiteSpace(mysql))
                throw new InvalidOperationException("Set FITNESS_TRACKING_MYSQL_CONNECTION to use MySQL.");

            return new FitnessDatabase(provider, mysql);
        }

        var sqlite = new DbConnectionStringBuilder
        {
            ConnectionString = settings["SqliteConnectionString"] ?? "Data Source=FitnessTracking.db"
        };

        // Older System.Data.SQLite settings include this version flag.
        sqlite.Remove("Version");

        if (sqlite.TryGetValue("Data Source", out var value)
            && value is string path
            && !Path.IsPathRooted(path))
        {
            sqlite["Data Source"] = Path.GetFullPath(path, AppContext.BaseDirectory);
        }

        return new FitnessDatabase(provider, sqlite.ConnectionString);

        #endregion
    }
}
