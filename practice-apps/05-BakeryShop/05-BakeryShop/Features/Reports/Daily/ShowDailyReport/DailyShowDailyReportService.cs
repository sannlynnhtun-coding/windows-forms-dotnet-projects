namespace BakeryShop.Features.Reports.Daily;

public sealed class DailyShowDailyReportService(BakeryShopDatabase database, BakerySession session, TimeProvider clock)
{
    public Result<BakeryDayReport> ShowDailyReport()
    {
        #region Read cash and stock activity from the same day snapshot

        if (!session.CanOperate)
            return Result<BakeryDayReport>.Failure("SIGN_IN_REQUIRED", "Sign in to view daily activity.");

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var day = BakeryBusinessDay.From(clock.GetUtcNow());
        var sales = connection
            .Query<ReportSale>(
            """
            SELECT Id,TotalMinor,Operator,PaidUtc FROM BakerySale
            WHERE PaidUtc>=@StartUtc AND PaidUtc<@EndUtc
            """,
            day,
            transaction)
            .ToList();
        var movements = connection
            .Query<StockMovement>(
            "SELECT * FROM BakeryMovement WHERE RecordedUtc>=@StartUtc AND RecordedUtc<@EndUtc",
            day,
            transaction)
            .ToList();
        var close = connection.QuerySingleOrDefault<ReportClose>(
            "SELECT CountedMinor,DifferenceMinor,Operator,ClosedUtc FROM BakeryDayClose WHERE Day=@Day",
            day,
            transaction);
        var low = BakeryCatalog
            .ReadProducts(connection, transaction)
            .Where(item => item.Active == 1 && item.Stock <= 3)
            .Select(item => new LowStockRow(item.Name, item.Stock.ToString("N0")))
            .Concat(
                BakeryCatalog
                    .ReadIngredients(connection, transaction)
                    .Where(item => item.Stock <= item.LowStock)
                    .Select(item => new LowStockRow(item.Name, $"{item.Stock:N0} {item.Unit}")))
            .ToList();

        transaction.Commit();

        #endregion

        #region Format the report for the overview and activity ledger

        var activity = sales
            .Select(
            sale => new BakeryActivity(
            "Sale",
            $"GC-{sale.Id} · {sale.TotalMinor.Money()}",
            sale.Operator,
            sale.PaidUtc))
            .ToList();

        activity.AddRange(
            movements.Select(
            entry => new BakeryActivity(
            entry.Kind,
            $"{entry.Delta:+#,0;-#,0} {entry.Unit} · {entry.Item}" + (entry.Note.Length == 0 ? "" : " · " + entry.Note),
            entry.Operator,
            entry.RecordedUtc)));

        if (close is not null)
            activity.Add(
                new(
                "Drawer closed",
                $"Counted {close.CountedMinor.Money()} · Difference {close.DifferenceMinor.SignedMoney()}",
                close.Operator,
                close.ClosedUtc));

        return Result<BakeryDayReport>.Success(
            new(
            day.Day,
            sales.Sum(sale => sale.TotalMinor),
            sales.Count,
            movements.Where(entry => entry.Kind == "Production").Sum(entry => entry.Delta),
            -movements.Where(entry => entry.Kind == "Waste").Sum(entry => entry.Delta),
            activity.OrderByDescending(row => row.RecordedUtc, StringComparer.Ordinal).ToList(),
            low));

        #endregion
    }

    private sealed record ReportSale(string Id, long TotalMinor, string Operator, string PaidUtc);

    private sealed record ReportClose(long CountedMinor, long DifferenceMinor, string Operator, string ClosedUtc);
}
