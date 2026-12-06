namespace CafeBilling.Shared.BusinessDays;

public sealed record CafeBusinessDay(string Day, string StartUtc, string EndUtc)
{
    internal static CafeBusinessDay From(DateTimeOffset utc)
    {
        #region Convert Rangoon midnight bounds to UTC strings

        var offset = TimeSpan.FromMinutes(390);
        var date = utc.ToOffset(offset).Date;
        var start = new DateTimeOffset(date, offset);

        return new(
            date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            start.UtcDateTime.ToString("O", CultureInfo.InvariantCulture),
            start.AddDays(1).UtcDateTime.ToString("O", CultureInfo.InvariantCulture));

        #endregion
    }

    internal long ReadExpected(IDbConnection connection, IDbTransaction? transaction = null)
    {
        #region Count settled cash only

        return connection.ExecuteScalar<long>(
            "SELECT COALESCE(SUM(TotalMinor),0) FROM CafeSale WHERE PaidUtc>=@StartUtc AND PaidUtc<@EndUtc",
            this,
            transaction);

        #endregion
    }
}
