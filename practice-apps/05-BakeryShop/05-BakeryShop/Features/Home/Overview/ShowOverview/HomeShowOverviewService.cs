namespace BakeryShop.Features.Home.Overview;

public sealed class HomeShowOverviewService(BakeryDailyActivityReader reader, BakerySession session)
{
    public Result<HomeOverview> ShowOverview()
    {
        #region Summarize the day's totals and five most recent entries for Home

        if (!session.CanOperate)
            return Result<HomeOverview>.Failure("SIGN_IN_REQUIRED", "Sign in to view daily activity.");

        var day = reader.ReadDailyActivity();
        var recent = day.Activity.Take(5).Select(entry => new OverviewActivityRow(entry.Kind, entry.Detail)).ToList();
        var lowStock = day.LowStock.Select(item => new OverviewStockRow(item.Item, item.OnHand)).ToList();

        return Result<HomeOverview>.Success(
            new(day.Day, day.SalesMinor, day.ReceiptCount, day.BakedUnits, day.WasteUnits, recent, lowStock));

        #endregion
    }
}
