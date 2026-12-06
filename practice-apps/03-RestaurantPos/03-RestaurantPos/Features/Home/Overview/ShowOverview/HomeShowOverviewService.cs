using RestaurantPos.Shared.Reporting;

namespace RestaurantPos.Features.Home.Overview;

public sealed class HomeShowOverviewService(DailySalesReader dailySales)
{
    public Result<OverviewResponse> ShowOverview(DateOnly day)
    {
        #region Show settled sales and receipt count for the selected date

        if (day == DateOnly.MaxValue || day == DateOnly.MinValue)
            return Result<OverviewResponse>.Failure("INVALID_DAY", "Choose a supported report date.");

        var receipts = dailySales.ReadReceipts(day);

        return Result<OverviewResponse>.Success(new(receipts.Sum(receipt => receipt.TotalMinor), receipts.Count));

        #endregion
    }
}
