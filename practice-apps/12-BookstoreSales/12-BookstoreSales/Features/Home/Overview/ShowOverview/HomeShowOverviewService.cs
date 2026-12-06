using BookstoreSales.Shared.Database;

namespace BookstoreSales.Features.Home.Overview;

public sealed class HomeShowOverviewService(BookstoreSalesDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.SalesCount, summary.TotalRevenueMinor, summary.BooksCount));

        #endregion
    }
}
