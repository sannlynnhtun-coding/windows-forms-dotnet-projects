namespace RestaurantPos.Shared.Database;

public sealed class RestaurantPosDatabase
{
    private readonly string _databasePath;

    public RestaurantPosDatabase(string? databasePath = null)
    {
        #region Resolve only this application's database location

        var baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "03-RestaurantPos");

        _databasePath = databasePath ?? Path.Combine(baseDir, "restaurantpos.db");

        var parent = Path.GetDirectoryName(Path.GetFullPath(_databasePath));

        if (parent is not null)
            Directory.CreateDirectory(parent);

        #endregion
    }

    public string DatabasePath => _databasePath;

    public Turso.Data.Sqlite.SqliteConnection OpenRestaurant()
    {
        #region Open the configured local database and additive restaurant schema

        var settings = TursoDb.BuildConnectionString(
            _databasePath,
            null,
            null,
            "A token is required for hosted Turso.",
            pooling: false,
            foreignKeys: true);
        var connection = TursoDb.OpenConnection(settings);

        try
        {
            RestaurantSchema.Ensure(connection);

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }

        #endregion
    }

    public (bool Success, string Role, string FullName) Authenticate(string username, string password)
    {
        #region Preserve the existing local practice role switch

        if (username.Equals("manager", StringComparison.OrdinalIgnoreCase) && password == "manager123")
            return (true, "Manager", "Restaurant Manager");

        if (username.Equals("waiter", StringComparison.OrdinalIgnoreCase) && password == "waiter123")
            return (true, "Waiter", "Floor Waiter");

        return (false, string.Empty, string.Empty);

        #endregion
    }

    public Dictionary<string, string> GetSettings()
    {
        #region Read existing application settings without changing legacy records

        using var connection = OpenRestaurant();

        connection.Execute("CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY,Value TEXT NOT NULL)");

        return connection.Query<SettingRow>("SELECT Key,Value FROM AppSettings").ToDictionary(
            row => row.Key,
            row => row.Value,
            StringComparer.OrdinalIgnoreCase);

        #endregion
    }

    public void SaveSetting(string key, string value)
    {
        #region Persist one application setting

        using var connection = OpenRestaurant();

        connection.Execute("CREATE TABLE IF NOT EXISTS AppSettings (Key TEXT PRIMARY KEY,Value TEXT NOT NULL)");

        connection.Execute(
            "INSERT INTO AppSettings(Key,Value) VALUES(@key,@value) ON CONFLICT(Key) DO UPDATE SET Value=@value",
            new
            {
                key,
                value
            });

        #endregion
    }

    private sealed record SettingRow(string Key, string Value);
}
