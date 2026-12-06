using CafeBilling.Shared.Reporting;

namespace CafeBilling.Features.Home.Overview;

public sealed class HomeShowOverviewService(DailySalesReader dailySales)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Show the daily sales overview

        var day = dailySales.ReadDailySales();

        return Result<OverviewResponse>.Success(new(day.Day, day.TotalMinor, day.Receipts, day.Popular));

        #endregion
    }
}
