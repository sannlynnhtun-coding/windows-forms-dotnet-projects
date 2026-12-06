using JewelryBilling.Shared.Database;

namespace JewelryBilling.Features.Home.Overview;

public sealed class HomeShowOverviewService(JewelryBillingDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.SalesCount, summary.TotalRevenueMinor, summary.ItemsCount));

        #endregion
    }
}
