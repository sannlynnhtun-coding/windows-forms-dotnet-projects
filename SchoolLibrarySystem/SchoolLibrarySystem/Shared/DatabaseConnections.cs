using global::Shared;
using System.Data.Common;


namespace SchoolLibrarySystem.Shared;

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
            return new SqliteConnection(connectionString);

        var url = System.Environment.GetEnvironmentVariable("SCHOOL_LIBRARY_TURSO_URL");
        var token = System.Environment.GetEnvironmentVariable("SCHOOL_LIBRARY_TURSO_AUTH_TOKEN");
        var path = System.IO.Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
            "SchoolLibrarySystem",
            "library.db");

        if (url.IsNullOrEmpty())
            return new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = path,
                    Mode = SqliteOpenMode.ReadWrite
                }.ConnectionString);

        if (token.IsNullOrEmpty())
            throw new System.InvalidOperationException("The School Library Turso authentication token is missing.");

        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = url
        };

        settings["Auth Token"] = token;

        return new SqliteConnection(settings.ConnectionString);

        #endregion
    }
}

#endregion
