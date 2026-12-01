namespace TursoDatabase;

public static class TursoDb
{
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
