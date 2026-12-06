namespace CafeBilling.Shared.Catalog;

public sealed record CafeVariant(long Id, string Product, string Category, string Size, long PriceMinor, long Available);

internal static class CafeCatalog
{
    internal static IReadOnlyList<CafeVariant> Read(IDbConnection connection)
    {
        #region Read product variants for both billing and owner maintenance

        return connection.Query<CafeVariant>("SELECT * FROM CafeVariant ORDER BY Category,Product,Id").ToList();

        #endregion
    }
}
