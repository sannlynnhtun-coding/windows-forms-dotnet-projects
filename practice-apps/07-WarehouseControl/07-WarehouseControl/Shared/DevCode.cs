using System.Diagnostics.CodeAnalysis;

namespace Shared;

public static class DevCode
{
    #region String extensions

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    #endregion

    #region Typed Turso reads

    internal static IReadOnlyList<T> ReadWarehouseRows<T>(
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

    #endregion
}
