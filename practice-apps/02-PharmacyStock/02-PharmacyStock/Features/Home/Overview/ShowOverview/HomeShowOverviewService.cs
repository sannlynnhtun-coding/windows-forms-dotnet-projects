using PharmacyStock.Shared.Database;

namespace PharmacyStock.Features.Home.Overview;

public sealed class HomeShowOverviewService(PharmacyStockDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(
            new(
            summary.SalesCount,
            summary.TotalRevenueMinor,
            summary.LowStockCount));

        #endregion
    }
}
