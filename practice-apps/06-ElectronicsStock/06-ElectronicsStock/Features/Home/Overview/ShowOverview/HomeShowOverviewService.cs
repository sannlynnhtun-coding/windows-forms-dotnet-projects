namespace ElectronicsStock.Features.Home.Overview;

public sealed class HomeShowOverviewService(StoreSummary summary, TechHubSession session, TimeProvider clock)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load today's native stock and cash activity

        if (!session.CanOperate)
            return Result<OverviewResponse>.Failure("SIGN_IN", "Sign in to view the store overview.");

        try
        {
            return Result<OverviewResponse>.Success(new(summary.Read(StoreDay.From(clock.GetUtcNow()))));
        }
        catch (SqliteException error)
        {
            Trace.TraceError("ShowOverview failed. Provider code {0}", error.SqliteErrorCode);

            return Result<OverviewResponse>.Failure("OVERVIEW", "The store overview could not be loaded.");
        }

        #endregion
    }
}
