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
        var settings = TursoDatabase.TursoDb.BuildConnectionString(
            path,
            url.IsNullOrEmpty() ? null : url,
            token,
            "The Library Management Turso authentication token is missing.",
            localMode: SqliteOpenMode.ReadWrite);

        return TursoDatabase.TursoDb.CreateConnection(settings);

        #endregion
    }
}

#endregion
