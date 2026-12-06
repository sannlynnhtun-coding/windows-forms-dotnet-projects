namespace BakeryShop.Shared.Database;

public sealed class BakeryShopDatabase
{
    private readonly string _connectionString;

    public BakeryShopDatabase(string? databasePath = null)
    {
        #region Resolve the existing local database through the common Turso library

        DatabasePath = Path.GetFullPath(
            databasePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            "05-BakeryShop",
            "bakeryshop.db"));

        var directory = Path.GetDirectoryName(DatabasePath);

        if (directory is not null)
            Directory.CreateDirectory(directory);

        _connectionString = TursoDb.BuildConnectionString(
            DatabasePath,
            null,
            null,
            "Turso auth token is required for remote sync.",
            pooling: false,
            foreignKeys: true);

        #endregion
    }

    public string DatabasePath
    {
        get;
    }

    public IDbConnection Open()
    {
        #region Open local Turso and verify the bakery schema

        var connection = TursoDb.OpenConnection(_connectionString);

        try
        {
            BakerySchema.Ensure(connection);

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
        using var connection = Open();

        return connection.QuerySingleOrDefault<string>("SELECT Value FROM AppSettings WHERE Key='OrgName'")
            ?? "GoldenCrust Bakery";
    }

    internal void SaveStoreName(string name)
    {
        using var connection = Open();

        connection.Execute(
            "INSERT INTO AppSettings (Key,Value) VALUES ('OrgName',@name) ON CONFLICT(Key) DO UPDATE SET Value=excluded.Value",
            new
            {
                name
            });
    }
}
