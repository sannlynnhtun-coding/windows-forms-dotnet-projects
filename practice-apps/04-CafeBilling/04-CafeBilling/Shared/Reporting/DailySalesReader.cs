namespace CafeBilling.Shared.Reporting;

public sealed class DailySalesReader(CafeBillingDatabase database, TimeProvider clock)
{
    internal SalesSnapshot ReadDailySales()
    {
        #region Read a consistent view of the current Rangoon day

        var day = CafeBusinessDay.From(clock.GetUtcNow());
        using var connection = database.OpenCafe();
        using var transaction = connection.BeginTransaction();
        var receipts = connection
            .Query<OverviewReceipt>(
            """
            SELECT Id,TotalMinor,TenderedMinor,PaidUtc FROM CafeSale
            WHERE PaidUtc>=@StartUtc AND PaidUtc<@EndUtc ORDER BY PaidUtc DESC,Id
            """,
            day,
            transaction)
            .ToList();
        var popular = new List<OverviewProduct>();

        using (var reader = connection.ExecuteReader(
            """
            SELECT l.Product,SUM(l.Quantity) AS Units FROM CafeSaleLine l JOIN CafeSale s ON s.Id=l.SaleId
            WHERE s.PaidUtc>=@StartUtc AND s.PaidUtc<@EndUtc GROUP BY l.Product
            ORDER BY Units DESC,l.Product LIMIT 5
            """,
            day,
            transaction))
        {
            while (reader.Read())
                popular.Add(new(reader.GetString(0), reader.GetInt64(1)));
        }

        transaction.Commit();

        return new(day.Day, receipts.Sum(receipt => receipt.TotalMinor), receipts, popular);

        #endregion
    }
}

#region Rows shared by Home and Reports

public sealed record OverviewReceipt(string Id, long TotalMinor, long TenderedMinor, string PaidUtc);

public sealed record OverviewProduct(string Product, long Units);

internal sealed record SalesSnapshot(
    string Day,
    long TotalMinor,
    IReadOnlyList<OverviewReceipt> Receipts,
    IReadOnlyList<OverviewProduct> Popular);

#endregion
