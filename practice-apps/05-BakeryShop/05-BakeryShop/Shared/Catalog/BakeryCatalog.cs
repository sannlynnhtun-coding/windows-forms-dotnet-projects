namespace BakeryShop.Shared.Catalog;

#region Catalog records

public sealed record BakeryProduct(
    long Id,
    string Name,
    string Category,
    long PriceMinor,
    string ShelfLife,
    long Stock,
    long Active)
{
    public override string ToString() => Name;
}

public sealed record BakeryIngredient(long Id, string Name, string Unit, long Stock, long LowStock)
{
    public override string ToString() => Name;
}

#endregion

internal static class BakeryCatalog
{
    internal static string[] Categories
    {
        get;
    } = ["Bread", "Pastry", "Cake"];

    internal static IReadOnlyList<BakeryProduct> ReadProducts(
        IDbConnection connection,
        IDbTransaction? transaction = null) =>
        connection
            .Query<BakeryProduct>("SELECT * FROM BakeryProduct ORDER BY Category,Name", transaction: transaction)
            .ToList();

    internal static IReadOnlyList<BakeryIngredient> ReadIngredients(
        IDbConnection connection,
        IDbTransaction? transaction = null) =>
        connection
            .Query<BakeryIngredient>("SELECT * FROM BakeryIngredient ORDER BY Name", transaction: transaction)
            .ToList();
}
