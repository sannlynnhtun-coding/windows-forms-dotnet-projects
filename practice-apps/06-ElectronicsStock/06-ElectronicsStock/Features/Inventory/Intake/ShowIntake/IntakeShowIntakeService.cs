namespace ElectronicsStock.Features.Inventory.Intake;

public sealed class IntakeShowIntakeService(
    StockCatalog catalog,
    StoreSummary summary,
    TechHubSession session,
    TimeProvider clock)
{
    public Result<ShowIntakeResponse> ShowIntake()
    {
        if (!session.CanOperate)
            return Result<ShowIntakeResponse>.Failure("SIGN_IN", "Sign in to view intake.");

        try
        {
            return Result<ShowIntakeResponse>.Success(
                new(
                catalog.Read(),
                summary.ReadIntake(
                StoreDay.From(
                clock.GetUtcNow()))));
        }
        catch (SqliteException error)
        {
            Trace.TraceError("ShowIntake failed. Provider code {0}", error.SqliteErrorCode);

            return Result<ShowIntakeResponse>.Failure("INTAKE", "Stock intake could not be loaded.");
        }
    }
}
