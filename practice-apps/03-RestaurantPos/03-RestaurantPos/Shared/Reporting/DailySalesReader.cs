using RestaurantPos.Shared.Database;

namespace RestaurantPos.Shared.Reporting;

public sealed class DailySalesReader(RestaurantPosDatabase database)
{
    internal IReadOnlyList<ReceiptRow> ReadReceipts(DateOnly day)
    {
        #region Read receipts in the Rangoon business day's UTC window

        var localStart = new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), TimeSpan.FromMinutes(390));
        var start = localStart.ToUniversalTime().ToString("O");
        var end = localStart.AddDays(1).ToUniversalTime().ToString("O");
        using var connection = database.OpenRestaurant();
        var receipts = connection
            .Query<ReceiptRow>(
            "SELECT * FROM RestaurantPayment WHERE PaidAt>=@start AND PaidAt<@end ORDER BY PaidAt,Id",
            new
            {
                start,
                end
            })
            .ToList();

        return receipts;

        #endregion
    }
}
