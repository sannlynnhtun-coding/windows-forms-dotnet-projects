namespace TursoDatabase;

public static class EmbeddedCommands
{
    public static IDataReader ReadRows(
        global::Turso.TursoConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values)
    {
        #region Return a caller owned reader

        return connection.ExecuteReader(CreateCommand(transaction, text, values));

        #endregion
    }

    public static int Execute(
        global::Turso.TursoConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values)
    {
        #region Execute within the caller transaction

        return connection.Execute(CreateCommand(transaction, text, values));

        #endregion
    }

    public static T? Scalar<T>(
        global::Turso.TursoConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values)
    {
        #region Read a scalar without changing provider conversion behavior

        return connection.ExecuteScalar<T>(CreateCommand(transaction, text, values));

        #endregion
    }

    public static CommandDefinition CreateCommand(
        DbTransaction? transaction,
        string text,
        (string Name, object? Value)[] values,
        CancellationToken cancellationToken = default)
    {
        #region Preserve untyped binding and the five second embedded command timeout

        return new CommandDefinition(
            text,
            new EmbeddedParameters(values),
            transaction,
            commandTimeout: 5,
            cancellationToken: cancellationToken);

        #endregion
    }

    private sealed class EmbeddedParameters((string Name, object? Value)[] values) : SqlMapper.IDynamicParameters
    {
        public void AddParameters(IDbCommand command, SqlMapper.Identity identity)
        {
            #region Bind provider values without imposing Dapper type mappings

            foreach (var value in values)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = value.Name;
                parameter.Value = value.Value ?? DBNull.Value;

                command.Parameters.Add(parameter);
            }

            #endregion
        }
    }
}
