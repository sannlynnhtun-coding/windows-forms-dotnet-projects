using QRCodeBarcode.Shared.Database;

namespace QRCodeBarcode.Features.Home.Overview;

public sealed class HomeShowOverviewService(QRCodeBarcodeDatabase database)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Load the existing dashboard totals

        var summary = database.GetDailySummary();

        return Result<OverviewResponse>.Success(new(summary.OpsCount, summary.TotalValueMinor, summary.RecordsCount));

        #endregion
    }
}
