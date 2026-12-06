using GroceryScanner.Shared.Database;

namespace GroceryScanner.Features.Home.Overview;

public sealed class HomeShowOverviewService(GroceryScannerDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.SalesCount, summary.TotalRevenueMinor, summary.SkusCount));

        #endregion
    }
}
