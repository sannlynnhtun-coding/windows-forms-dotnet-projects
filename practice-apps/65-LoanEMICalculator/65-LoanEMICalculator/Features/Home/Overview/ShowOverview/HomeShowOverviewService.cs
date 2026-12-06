using LoanEMICalculator.Shared.Database;

namespace LoanEMICalculator.Features.Home.Overview;

public sealed class HomeShowOverviewService(LoanEMICalculatorDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
