using RestaurantPos.Shared.Reporting;

namespace RestaurantPos.Features.Reports.Sales;

public sealed class SalesShowDailySalesService(DailySalesReader dailySales)
{
    public Result<DailySales> ShowDailySales(DateOnly day)
    {
        #region Compute Rangoon business day as an exact UTC interval

        if (day == DateOnly.MaxValue || day == DateOnly.MinValue)
            return Result<DailySales>.Failure("INVALID_DAY", "Choose a supported report date.");

        var receipts = dailySales.ReadReceipts(day);

        return Result<DailySales>.Success(new(day, receipts, receipts.Sum(receipt => receipt.TotalMinor)));

        #endregion
    }
}
