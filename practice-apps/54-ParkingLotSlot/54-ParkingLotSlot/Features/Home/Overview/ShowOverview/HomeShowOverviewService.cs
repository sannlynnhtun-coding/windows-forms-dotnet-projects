using ParkingLotSlot.Shared.Database;

namespace ParkingLotSlot.Features.Home.Overview;

public sealed class HomeShowOverviewService(ParkingLotSlotDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
