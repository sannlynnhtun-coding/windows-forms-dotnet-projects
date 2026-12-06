namespace BakeryShop.Features.Reports.Daily;

public sealed class DailyShowDailyReportService(BakeryDailyActivityReader reader, BakerySession session)
{
    public Result<BakeryDayReport> ShowDailyReport()
    {
        #region Show the full daily ledger and stock alerts for signed-in staff

        if (!session.CanOperate)
            return Result<BakeryDayReport>.Failure("SIGN_IN_REQUIRED", "Sign in to view daily activity.");

        var day = reader.ReadDailyActivity();
        var activity = day
            .Activity
            .Select(entry => new BakeryActivity(entry.Kind, entry.Detail, entry.Operator, entry.RecordedUtc))
            .ToList();
        var lowStock = day.LowStock.Select(item => new LowStockRow(item.Item, item.OnHand)).ToList();

        return Result<BakeryDayReport>.Success(
            new(day.Day, day.SalesMinor, day.ReceiptCount, day.BakedUnits, day.WasteUnits, activity, lowStock));

        #endregion
    }
}
