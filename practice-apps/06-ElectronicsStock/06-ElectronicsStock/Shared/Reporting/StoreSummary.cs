namespace ElectronicsStock.Shared.Reporting;

#region Shared report contracts

public sealed record SalesTotals(long Receipts, long TotalMinor);

public sealed record SalesRecord(long Id, string Operator, long TotalMinor);

public sealed record StoreActivity(string Event, string Sku, long Quantity, string Operator, long? SaleId);

public sealed record IntakeRecord(string Product, long Quantity, string Operator);

public sealed record StoreSnapshot(
    DateOnly Date,
    SalesTotals Totals,
    IReadOnlyList<StockProduct> Stock,
    IReadOnlyList<SalesRecord> Receipts,
    IReadOnlyList<StoreActivity> Activity);

public sealed class StoreSummary(ElectronicsStockDatabase database)
{
    public IReadOnlyList<IntakeRecord> ReadIntake(DateOnly date)
    {
        using var connection = database.Open();

        return connection.ReadStockRows(
            TursoDb.CreateCommand(
            null,
            """
            SELECT p.Name AS Product, SUM(m.Quantity) AS Quantity, m.Operator
            FROM TechHubMovement m JOIN TechHubProduct p ON p.Sku=m.Sku
            WHERE m.Day=@day AND m.Event='Received into stock'
            GROUP BY m.Sku,m.Operator,m.OccurredUtc,p.Name ORDER BY MAX(m.Id) DESC LIMIT 20
            """,
            [("day", StoreDay.Key(date))]),
            row => new IntakeRecord(
                row.GetString(0),
                row.GetInt64(1),
                row.GetString(
                2)));
    }

    public StoreSnapshot Read(DateOnly date)
    {
        #region Read totals, stock counts, receipts and recent movements

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var parameters = new (string, object?)[] { ("day", StoreDay.Key(date)) };
        var totals = connection
            .ReadStockRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT COUNT(*) AS Receipts, COALESCE(SUM(TotalMinor),0) AS TotalMinor FROM TechHubSale WHERE Day=@day
            """,
            parameters),
            row => new SalesTotals(row.GetInt64(0), row.GetInt64(1)))
            .Single();
        var stock = StockCatalog.Read(connection, transaction, includeInactive: true);
        var receipts = connection.ReadStockRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT Id,Operator,TotalMinor FROM TechHubSale WHERE Day=@day ORDER BY Id DESC
            """,
            parameters),
            row => new SalesRecord(row.GetInt64(0), row.GetString(1), row.GetInt64(2)));
        var activity = connection.ReadStockRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT Event,Sku,Quantity,Operator,SaleId FROM TechHubMovement
            WHERE Day=@day AND Event <> 'Opening stock' ORDER BY Id DESC LIMIT 20
            """,
            parameters),
            row => new StoreActivity(
                row.GetString(0),
                row.GetString(1),
                row.GetInt64(2),
                row.GetString(3),
                row.OptionalInteger(4)));

        return new(date, totals, stock, receipts, activity);

        #endregion
    }
}

#endregion
