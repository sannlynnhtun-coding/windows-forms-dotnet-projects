namespace BakeryShop.Shared;

internal sealed record BakeryBusinessDay(string Day, string StartUtc, string EndUtc)
{
    internal static BakeryBusinessDay From(DateTimeOffset utc)
    {
        #region Calculate Rangoon midnight boundaries in UTC

        var offset = TimeSpan.FromMinutes(390);
        var start = new DateTimeOffset(utc.ToOffset(offset).Date, offset);

        return new(
            start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Timestamp(start),
            Timestamp(
            start.AddDays(
            1)));

        #endregion
    }

    internal static string Timestamp(DateTimeOffset sample) => sample.UtcDateTime.ToString(
        "O",
        CultureInfo.InvariantCulture);

    internal long ExpectedCash(IDbConnection connection, IDbTransaction transaction) =>
        connection.ExecuteScalar<long>(
            "SELECT COALESCE(SUM(TotalMinor),0) FROM BakerySale WHERE PaidUtc>=@StartUtc AND PaidUtc<@EndUtc",
            this,
            transaction);
}
