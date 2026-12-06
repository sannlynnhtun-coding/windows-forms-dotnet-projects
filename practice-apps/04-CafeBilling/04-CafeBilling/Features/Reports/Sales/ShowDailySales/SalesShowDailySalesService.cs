namespace CafeBilling.Features.Reports.Sales;

public sealed class SalesShowDailySalesService(CafeBillingDatabase database, TimeProvider clock)
{
    public Result<DailySales> ShowDailySales()
    {
        #region Read a consistent view of the current Rangoon day

        var day = CafeBusinessDay.From(clock.GetUtcNow());
        using var connection = database.OpenCafe();
        using var transaction = connection.BeginTransaction();
        var receipts = connection
            .Query<DailyReceipt>(
            """
            SELECT Id,TotalMinor,TenderedMinor,PaidUtc FROM CafeSale
            WHERE PaidUtc>=@StartUtc AND PaidUtc<@EndUtc ORDER BY PaidUtc DESC,Id
            """,
            day,
            transaction)
            .ToList();
        var popular = new List<PopularProduct>();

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

        return Result<DailySales>.Success(new(day.Day, receipts.Sum(receipt => receipt.TotalMinor), receipts, popular));

        #endregion
    }
}
