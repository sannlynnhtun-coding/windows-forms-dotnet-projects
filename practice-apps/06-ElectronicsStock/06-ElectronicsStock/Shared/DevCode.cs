namespace Shared;

public static class DevCode
{
    #region String extensions

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    #endregion

    #region Typed Turso result readers

    internal static IReadOnlyList<T> ReadStockRows<T>(
        this IDbConnection connection,
        CommandDefinition command,
        Func<IDataRecord, T> map)
    {
        using var reader = connection.ExecuteReader(command);
        var rows = new List<T>();

        while (reader.Read())
            rows.Add(map(reader));

        return rows;
    }

    internal static string? OptionalText(this IDataRecord record, int ordinal) =>
        record.IsDBNull(ordinal) ? null : record.GetString(ordinal);

    internal static long? OptionalInteger(this IDataRecord record, int ordinal) =>
        record.IsDBNull(ordinal) ? null : record.GetInt64(ordinal);

    #endregion
}
