using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Reports.Sales;

public sealed class SalesShowDailySalesService(RestaurantPosDatabase database)
{
    public Result<DailySales> ShowDailySales(DateOnly day)
    {
        #region Compute Rangoon business day as an exact UTC interval

        if (day == DateOnly.MaxValue || day == DateOnly.MinValue)
            return Result<DailySales>.Failure("INVALID_DAY", "Choose a supported report date.");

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

        return Result<DailySales>.Success(new(day, receipts, receipts.Sum(receipt => receipt.TotalMinor)));

        #endregion
    }
}
