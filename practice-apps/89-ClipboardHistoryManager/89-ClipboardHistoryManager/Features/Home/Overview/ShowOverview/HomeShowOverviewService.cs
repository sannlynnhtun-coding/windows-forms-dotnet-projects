using ClipboardHistoryManager.Shared.Database;

namespace ClipboardHistoryManager.Features.Home.Overview;

public sealed class HomeShowOverviewService(ClipboardHistoryManagerDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
