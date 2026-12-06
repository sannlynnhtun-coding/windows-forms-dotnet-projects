using HardwareBilling.Shared.Database;

namespace HardwareBilling.Features.Home.Overview;

public sealed class HomeShowOverviewService(HardwareDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.SalesCount, summary.TotalRevenueMinor, summary.ItemsCount));

        #endregion
    }
}
