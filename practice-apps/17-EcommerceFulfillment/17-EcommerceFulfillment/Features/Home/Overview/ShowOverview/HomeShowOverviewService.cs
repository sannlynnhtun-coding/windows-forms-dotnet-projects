using EcommerceFulfillment.Shared.Database;

namespace EcommerceFulfillment.Features.Home.Overview;

public sealed class HomeShowOverviewService(EcommerceFulfillmentDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.ItemsCount));

        #endregion
    }
}
