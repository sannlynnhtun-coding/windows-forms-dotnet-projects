using InvoiceGenerator.Shared.Database;

namespace InvoiceGenerator.Features.Home.Overview;

public sealed class HomeShowOverviewService(InvoiceGeneratorDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.ItemsCount));

        #endregion
    }
}
