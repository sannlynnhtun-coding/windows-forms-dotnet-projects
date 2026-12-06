using WholesaleDistribution.Shared.Database;

namespace WholesaleDistribution.Features.Home.Overview;

public sealed class HomeShowOverviewService(WholesaleDistributionDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OrdersCount, summary.TotalRevenueMinor, summary.SkusCount));

        #endregion
    }
}
