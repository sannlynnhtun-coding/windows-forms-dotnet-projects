using GarmentPos.Shared.Database;

namespace GarmentPos.Features.Home.Overview;

public sealed class HomeShowOverviewService(GarmentPosDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(
            new(
            summary.SalesCount,
            summary.TotalRevenueMinor,
            summary.VariantsCount));

        #endregion
    }
}
