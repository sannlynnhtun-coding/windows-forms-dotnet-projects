using VendorProcurement.Shared.Database;

namespace VendorProcurement.Features.Home.Overview;

public sealed class HomeShowOverviewService(VendorProcurementDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.ItemsCount));

        #endregion
    }
}
