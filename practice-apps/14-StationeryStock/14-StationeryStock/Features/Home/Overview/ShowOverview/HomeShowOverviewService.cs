using StationeryStock.Shared.Database;

namespace StationeryStock.Features.Home.Overview;

public sealed class HomeShowOverviewService(StationeryStockDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(
            new(
            summary.IssuesCount,
            summary.TotalRevenueMinor,
            summary.LowStockCount));

        #endregion
    }
}
