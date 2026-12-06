using ElectronicsStock.Shared.Database;

namespace ElectronicsStock.Features.Home.Overview;

public sealed class HomeShowOverviewService(ElectronicsStockDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.SalesCount, summary.TotalRevenueMinor, summary.UnitsCount));

        #endregion
    }
}
