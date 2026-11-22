using Microsoft.Data.Sqlite;
using System.Diagnostics.CodeAnalysis;

namespace Shared;

public static class DevCode
{
    #region String validation

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value) => string.IsNullOrWhiteSpace(value);

    public static bool IsNullOrZeroLength([NotNullWhen(false)] this string? value) => string.IsNullOrEmpty(value);

    #endregion

    #region Parameterized database commands

    public static SqliteCommand Command(this SqliteConnection connection, SqliteTransaction? transaction,
        string text, params (string Name, object? Value)[] values)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = text;
        command.CommandTimeout = 5;

        foreach (var value in values)
            command.Parameters.AddWithValue(value.Name, value.Value ?? DBNull.Value);

        return command;
    }

    public static int Apply(this SqliteConnection connection, SqliteTransaction? transaction,
        string text, params (string Name, object? Value)[] values)
    {
        using var command = connection.Command(transaction, text, values);

        return command.ExecuteNonQuery();
    }

    public static long Number(this SqliteConnection connection, SqliteTransaction? transaction,
        string text, params (string Name, object? Value)[] values)
    {
        using var command = connection.Command(transaction, text, values);
        var value = command.ExecuteScalar();

        return value is null or DBNull ? 0 : Convert.ToInt64(value);
    }

    #endregion
}
