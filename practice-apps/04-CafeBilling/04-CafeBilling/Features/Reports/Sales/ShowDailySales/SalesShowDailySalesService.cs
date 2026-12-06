using CafeBilling.Shared.Reporting;

namespace CafeBilling.Features.Reports.Sales;

public sealed class SalesShowDailySalesService(DailySalesReader dailySales)
{
    public Result<DailySales> ShowDailySales()
    {
        #region Shape the shared sales figures for the reports workflow

        var day = dailySales.ReadDailySales();
        var receipts = day
            .Receipts
            .Select(
            row => new DailyReceipt(
            row.Id,
            row.TotalMinor,
            row.TenderedMinor,
            row.PaidUtc))
            .ToList();
        var popular = day.Popular.Select(row => new PopularProduct(row.Product, row.Units)).ToList();

        return Result<DailySales>.Success(new(day.Day, day.TotalMinor, receipts, popular));

        #endregion
    }
}
