using HRLeaveShift.Shared.Database;

namespace HRLeaveShift.Features.Home.Overview;

public sealed class HomeShowOverviewService(HRLeaveShiftDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
