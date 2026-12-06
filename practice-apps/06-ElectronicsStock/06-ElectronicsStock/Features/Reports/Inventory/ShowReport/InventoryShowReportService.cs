namespace ElectronicsStock.Features.Reports.Inventory;

public sealed class InventoryShowReportService(StoreSummary summary, TechHubSession session)
{
    public Result<ShowReportResponse> ShowReport(ShowReportRequest request)
    {
        #region Confirm the operator and load the requested business day

        if (!session.CanOperate)
            return Result<ShowReportResponse>.Failure("SIGN_IN", "Sign in to view the reports.");

        try
        {
            return Result<ShowReportResponse>.Success(new(summary.Read(request.Date)));
        }
        catch (SqliteException error)
        {
            Trace.TraceError("ShowReport failed for {0}. Provider code {1}", request.Date, error.SqliteErrorCode);

            return Result<ShowReportResponse>.Failure(
                "REPORT",
                "The report could not be loaded. Select the date again to retry.");
        }

        #endregion
    }
}
