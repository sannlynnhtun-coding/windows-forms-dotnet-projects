using System;
using System.IO;
using global::Shared;

namespace MemberManagementSystem.Shared;

public sealed class MemberDatabase(string filePath, string remoteUrl, string authToken)
{
    public MemberDatabase(string filePath) : this(filePath, null, null)
    {
    }

    public SqliteConnection OpenConnection()
    {
        #region Create directory

        var useLocalDatabase = remoteUrl.IsNullOrEmpty();

        if (useLocalDatabase)
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath)));

        #endregion

        #region Prepare connection

        var options = new SqliteConnectionStringBuilder
        {
            DataSource = useLocalDatabase ? filePath : remoteUrl
        };

        if (!useLocalDatabase)
        {
            if (authToken.IsNullOrEmpty())
                throw new InvalidOperationException(
                    "Set MEMBER_MANAGEMENT_TURSO_AUTH_TOKEN to connect to the configured Turso database.");

            options["Auth Token"] = authToken;
        }

        var connection = TursoDatabase.TursoDb.CreateConnection(options.ConnectionString);

        #endregion

        #region Execute operation and handle failures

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
}
