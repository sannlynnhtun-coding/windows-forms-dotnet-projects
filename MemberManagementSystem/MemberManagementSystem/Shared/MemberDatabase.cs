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

        var settings = TursoDatabase.TursoDb.BuildConnectionString(
            filePath,
            useLocalDatabase ? null : remoteUrl,
            authToken,
            "Set MEMBER_MANAGEMENT_TURSO_AUTH_TOKEN to connect to the configured Turso database.");

        return TursoDatabase.TursoDb.OpenConnection(settings);

        #endregion
    }
}
