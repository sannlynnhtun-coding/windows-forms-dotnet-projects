using HealthInsuranceClaim.Shared.Database;

namespace HealthInsuranceClaim.Features.Home.Overview;

public sealed class HomeShowOverviewService(HealthInsuranceClaimDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
