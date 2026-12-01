using global::Shared;
using System.Data.Common;


namespace LibraryManagementSystem.Shared;

#region Related declarations

public interface IDatabaseConnections
{
    DbConnection CreateConnection(string connectionString = null);
}

public sealed class DatabaseConnections : IDatabaseConnections
{
    public DbConnection CreateConnection(string connectionString = null)
    {
        #region Resolve application database settings

        if (connectionString is not null)
            return TursoDatabase.TursoDb.CreateConnection(connectionString);

        var url = System.Environment.GetEnvironmentVariable("LIBRARY_MANAGEMENT_TURSO_URL");
        var token = System.Environment.GetEnvironmentVariable("LIBRARY_MANAGEMENT_TURSO_AUTH_TOKEN");
        var path = System.IO.Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
            "LibraryManagementSystem",
            "library.db");

        if (url.IsNullOrEmpty())
            return TursoDatabase.TursoDb.CreateConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = path,
                    Mode = SqliteOpenMode.ReadWrite
                }.ConnectionString);

        if (token.IsNullOrEmpty())
            throw new System.InvalidOperationException("The Library Management Turso authentication token is missing.");

        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = url
        };

        settings["Auth Token"] = token;

        return TursoDatabase.TursoDb.CreateConnection(settings.ConnectionString);

        #endregion
    }
}

#endregion
