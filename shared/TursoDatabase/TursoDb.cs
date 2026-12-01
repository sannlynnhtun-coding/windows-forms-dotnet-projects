namespace TursoDatabase;

public static class TursoDb
{
    public static void VacuumInto(DbConnection connection, string destination, int commandTimeout = 120)
    {
        #region Escape the file path literal required by Turso

        var escapedPath = destination.Replace("'", "''");

        connection.Execute($"VACUUM INTO '{escapedPath}'", commandTimeout: commandTimeout);

        #endregion
    }

    public static string BuildConnectionString(
        string localPath,
        string? remoteUrl,
        string? authToken,
        string missingTokenMessage,
        SqliteOpenMode localMode = SqliteOpenMode.ReadWriteCreate,
        bool? pooling = null,
        bool? foreignKeys = null)
    {
        #region Preserve local and remote connection settings

        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = remoteUrl ?? localPath
        };

        if (remoteUrl is null)
            settings.Mode = localMode;

        if (pooling.HasValue)
            settings.Pooling = pooling.Value;

        if (foreignKeys.HasValue)
            settings.ForeignKeys = foreignKeys.Value;

        if (remoteUrl is not null)
        {
            if (string.IsNullOrWhiteSpace(authToken))
                throw new InvalidOperationException(missingTokenMessage);

            settings["Auth Token"] = authToken;
        }

        return settings.ConnectionString;

        #endregion
    }

    public static bool IsDuplicateKey(SqliteException exception)
    {
        #region Recognize primary and unique key error codes

        return exception.SqliteExtendedErrorCode is 1555 or 2067;

        #endregion
    }

    public static bool IsDuplicateRecord(SqliteException exception)
    {
        #region Preserve compatibility provider message fallback

        return IsDuplicateKey(exception)
            || exception.Message.Contains("UNIQUE constraint failed:", StringComparison.OrdinalIgnoreCase);

        #endregion
    }

    public static bool IsConstraintViolation(Exception exception)
    {
        #region Preserve embedded provider constraint classification

        return exception.Message.Contains("constraint failed", StringComparison.OrdinalIgnoreCase);

        #endregion
    }

    public static global::Turso.TursoConnection CreateEmbeddedConnection(string connectionString)
    {
        #region Preserve the embedded provider used by practice workspaces

        return new global::Turso.TursoConnection(connectionString);

        #endregion
    }

    public static DataTable ReadTable(
        DbConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        #region Load rows while preserving caller connection and transaction ownership

        using var reader = connection.ExecuteReader(CreateCommand(transaction, text, parameters));
        var table = new DataTable();

        table.Load(reader);

        return table;

        #endregion
    }

    public static SqliteConnection CreateConnection(string? connectionString)
    {
        #region Create a caller owned connection

        return new SqliteConnection(connectionString);

        #endregion
    }

    public static SqliteConnection OpenConnection(string? connectionString)
    {
        #region Open and transfer ownership only on success

        var connection = CreateConnection(connectionString);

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

    public static CommandDefinition CreateCommand(
        DbTransaction? transaction,
        string text,
        (string Name, object? Value)[] parameters,
        CancellationToken cancellationToken = default)
    {
        #region Bind values without interpolating SQL

        var values = new DynamicParameters();

        foreach (var parameter in parameters)
            values.Add(parameter.Name, parameter.Value);

        return new CommandDefinition(text, values, transaction, cancellationToken: cancellationToken);

        #endregion
    }
}
