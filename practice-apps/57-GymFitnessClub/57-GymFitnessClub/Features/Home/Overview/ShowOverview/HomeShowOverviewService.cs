using GymFitnessClub.Shared.Database;

namespace GymFitnessClub.Features.Home.Overview;

public sealed class HomeShowOverviewService(GymFitnessClubDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
