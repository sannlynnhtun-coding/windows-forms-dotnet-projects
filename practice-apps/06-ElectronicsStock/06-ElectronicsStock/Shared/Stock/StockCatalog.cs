namespace ElectronicsStock.Shared.Stock;

#region Catalog contracts and shared stock policy

public sealed record StockProduct(
    string Sku,
    string Name,
    string Brand,
    string Model,
    string Category,
    string Tracking,
    long PriceMinor,
    long WarrantyMonths,
    long Active,
    long Available);

public sealed class StockCatalog(ElectronicsStockDatabase database)
{
    private const string CatalogSql = """
        SELECT Sku, Name, Brand, Model, Category, Tracking, PriceMinor, WarrantyMonths, Active,
               CASE WHEN Tracking='None' THEN BulkStock ELSE
                   (SELECT COUNT(*) FROM TechHubUnit u WHERE u.Sku=p.Sku AND u.SaleId IS NULL)
               END AS Available
        FROM TechHubProduct p
        """;

    private const string CategoryOrder = """
        ORDER BY CASE Category WHEN 'Phones' THEN 1 WHEN 'Audio' THEN 2 WHEN 'Computers' THEN 3 ELSE 4 END, Sku
        """;

    public IReadOnlyList<StockProduct> Read(bool includeInactive = false)
    {
        using var connection = database.Open();

        return Read(connection, null, includeInactive);
    }

    internal static IReadOnlyList<StockProduct> Read(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        bool includeInactive) =>
        connection.ReadStockRows(
            TursoDb.CreateCommand(
                transaction,
                CatalogSql + " WHERE Active=1 OR @all=1 " + CategoryOrder,
                [("all", includeInactive)]),
            ReadProduct);

    public IReadOnlyList<string> ReadAvailableIdentifiers(string sku)
    {
        using var connection = database.Open();

        return connection.ReadStockRows(
            TursoDb.CreateCommand(
            null,
            """
            SELECT u.Identifier FROM TechHubUnit u
            JOIN TechHubProduct p ON p.Sku=u.Sku
            WHERE p.Active=1 AND u.Sku=@sku AND u.SaleId IS NULL ORDER BY u.Identifier
            """,
            [("sku", sku)]),
            row => row.GetString(0));
    }

    internal static StockProduct? Find(SqliteConnection connection, SqliteTransaction transaction, string sku) =>
        connection
            .ReadStockRows(
            TursoDb.CreateCommand(transaction, CatalogSql + " WHERE Sku=@sku", [("sku", sku)]),
            ReadProduct)
            .SingleOrDefault();

    private static StockProduct ReadProduct(IDataRecord row) =>
        new(
            row.GetString(0),
            row.GetString(1),
            row.GetString(2),
            row.GetString(3),
            row.GetString(4),
            row.GetString(5),
            row.GetInt64(6),
            row.GetInt64(7),
            row.GetInt64(8),
            row.GetInt64(9));
}

public static class DeviceIdentifier
{
    public static string? Normalize(string tracking, string value)
    {
        var clean = value.Trim().ToUpperInvariant();

        return tracking switch
        {
            "IMEI" when clean.Length == 15 && clean.All(char.IsAsciiDigit) => clean,
            "Serial" when clean.Length is > 0 and <= 64 && !clean.Any(char.IsControl) => clean,
            _ => null
        };
    }
}

public static class StoreDay
{
    public static DateOnly From(DateTimeOffset instant) => DateOnly.FromDateTime(
        instant
        .ToOffset(
        TimeSpan.FromMinutes(
        390))
        .DateTime);

    public static string Key(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static string Timestamp(DateTimeOffset instant) => instant.ToUniversalTime().ToString(
        "O",
        CultureInfo.InvariantCulture);
}

internal static class StockRules
{
    internal const long MaximumPrice = 999_999_999;

    internal static IReadOnlyList<string> Categories
    {
        get;
    } = ["Phones", "Audio", "Computers", "Accessories"];

    internal static IReadOnlyList<string> TrackingTypes
    {
        get;
    } = ["None", "IMEI", "Serial"];
}

#endregion
