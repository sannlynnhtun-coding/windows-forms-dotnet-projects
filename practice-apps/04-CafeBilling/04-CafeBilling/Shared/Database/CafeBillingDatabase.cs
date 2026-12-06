namespace CafeBilling.Shared.Database;

public sealed class CafeBillingDatabase
{
    private readonly string _databasePath;

    public CafeBillingDatabase(string? databasePath = null)
    {
        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "04-CafeBilling");

        _databasePath = databasePath ?? Path.Combine(baseDir, "cafebilling.db");

        var parent = Path.GetDirectoryName(Path.GetFullPath(_databasePath));

        if (parent is not null)
            Directory.CreateDirectory(parent);
    }

    public string DatabasePath => _databasePath;

    public IDbConnection OpenCafe()
    {
        #region Open local café storage through the common Turso library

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
            CafeSchema.Ensure(connection);

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }

        #endregion
    }

    internal string ReadStoreName()
    {
        #region Read the existing store-name preference

        using var connection = OpenSettings();

        return connection.QuerySingleOrDefault<string>("SELECT Value FROM AppSettings WHERE Key = 'OrgName'")
            ?? "RoastHouse Café";

        #endregion
    }

    internal void SaveStoreName(string name)
    {
        #region Update the preference without changing other legacy settings

        using var connection = OpenSettings();

        connection.Execute(
            "INSERT INTO AppSettings (Key, Value) VALUES ('OrgName', @Name) ON CONFLICT(Key) DO UPDATE SET Value = excluded.Value",
            new
            {
                Name = name
            });

        #endregion
    }

    private IDbConnection OpenSettings()
    {
        #region Keep the existing settings table compatible with older databases

        var connection = OpenCafe();

        try
        {
            connection.Execute("CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY, Value TEXT NOT NULL)");

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }

        #endregion
    }
}
