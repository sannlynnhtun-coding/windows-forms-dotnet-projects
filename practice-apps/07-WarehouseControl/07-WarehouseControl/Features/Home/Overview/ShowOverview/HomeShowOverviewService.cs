using WarehouseControl.Shared.Database;

namespace WarehouseControl.Features.Home.Overview;

public sealed class HomeShowOverviewService(WarehouseControlDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.MovementsCount, summary.TotalValueMinor, summary.SkusCount));

        #endregion
    }
}
