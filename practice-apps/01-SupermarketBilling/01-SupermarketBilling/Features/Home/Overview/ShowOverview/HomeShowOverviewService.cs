using SupermarketBilling.Shared.Database;

namespace SupermarketBilling.Features.Home.Overview;

public sealed class HomeShowOverviewService(SupermarketDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(
            new(
            summary.SalesCount,
            summary.TotalRevenueMinor,
            summary.LowStockCount));

        #endregion
    }
}
