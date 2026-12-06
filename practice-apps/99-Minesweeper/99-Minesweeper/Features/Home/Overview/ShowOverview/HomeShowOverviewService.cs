using Minesweeper.Shared.Database;

namespace Minesweeper.Features.Home.Overview;

public sealed class HomeShowOverviewService(MinesweeperDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
