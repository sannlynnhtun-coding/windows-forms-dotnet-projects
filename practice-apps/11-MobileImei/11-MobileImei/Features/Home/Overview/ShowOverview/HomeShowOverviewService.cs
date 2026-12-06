using MobileImei.Shared.Database;

namespace MobileImei.Features.Home.Overview;

public sealed class HomeShowOverviewService(MobileImeiDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.SalesCount, summary.TotalRevenueMinor, summary.PhonesCount));

        #endregion
    }
}
