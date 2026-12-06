namespace WarehouseControl.Shared.Inventory;

public sealed class InventoryCatalog(WarehouseControlDatabase database, WarehouseSession session)
{
    private const string ProductsSql = """
        SELECT p.Sku,p.Name,p.Threshold,p.Active,COALESCE(SUM(b.Quantity),0)
        FROM DocklineProduct p LEFT JOIN DocklineBalance b ON b.Sku=p.Sku
        GROUP BY p.Sku,p.Name,p.Threshold,p.Active
        ORDER BY CASE p.Sku WHEN 'SEAL-48' THEN 0 ELSE 1 END,p.Name,p.Sku
        """;

    private const string LocationsSql = """
        SELECT l.Code,l.Name,l.Active,COALESCE(SUM(b.Quantity),0)
        FROM DocklineLocation l LEFT JOIN DocklineBalance b ON b.Bin=l.Code
        GROUP BY l.Code,l.Name,l.Active ORDER BY l.Code
        """;

    public Result<InventorySnapshot> Read()
    {
        #region Load balances and the master records as one snapshot

        if (!session.CanOperate)
            return Result<InventorySnapshot>.Failure("SIGN_IN", "Sign in to view warehouse stock.");

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction(deferred: true);
        var products = ReadProducts(connection, transaction);
        var locations = ReadLocations(connection, transaction);
        var low = products.ToDictionary(item => item.Sku, item => item.IsLow);
        var balances = connection.ReadWarehouseRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT b.Sku,p.Name,b.Bin,l.Name,b.Quantity
            FROM DocklineBalance b JOIN DocklineProduct p ON p.Sku=b.Sku JOIN DocklineLocation l ON l.Code=b.Bin
            WHERE b.Quantity>0 ORDER BY b.Bin,p.Name,p.Sku
            """,
            []),
            row => new WarehouseBalance(
            row.GetString(0),
                row.GetString(1),
                row.GetString(2),
                row.GetString(3),
                row.GetInt64(4),
                low[row.GetString(
                0)]));

        return Result<InventorySnapshot>.Success(new(products, locations, balances));

        #endregion
    }

    internal static IReadOnlyList<WarehouseProduct> ReadProducts(
        SqliteConnection connection,
        SqliteTransaction transaction) =>
        connection.ReadWarehouseRows(
            TursoDb.CreateCommand(transaction, ProductsSql, []),
            row => new WarehouseProduct(
                row.GetString(0),
                row.GetString(1),
                row.GetInt64(2),
                row.GetInt64(3) != 0,
                row.GetInt64(
                4)));

    internal static IReadOnlyList<WarehouseLocation> ReadLocations(
        SqliteConnection connection,
        SqliteTransaction transaction) =>
        connection.ReadWarehouseRows(
            TursoDb.CreateCommand(transaction, LocationsSql, []),
            row => new WarehouseLocation(row.GetString(0), row.GetString(1), row.GetInt64(2) != 0, row.GetInt64(3)));
}
