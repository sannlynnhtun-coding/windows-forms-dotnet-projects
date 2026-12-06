using SpareParts.Shared.Database;

namespace SpareParts.Features.Home.Overview;

public sealed class HomeShowOverviewService(SparePartsDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.SalesCount, summary.TotalRevenueMinor, summary.PartsCount));

        #endregion
    }
}
