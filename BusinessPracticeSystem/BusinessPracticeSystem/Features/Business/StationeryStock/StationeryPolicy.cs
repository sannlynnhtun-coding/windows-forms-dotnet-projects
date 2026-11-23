using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using Microsoft.Data.Sqlite;
using Shared;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

internal static class StationeryPolicy
{
    internal static IReadOnlyList<StationeryProduct> Read(
        SqliteConnection connection,
        string scope,
        string search,
        CatalogCapability catalog,
        StockCapability stock,
        CancellationToken cancellationToken)
    {
        #region Read available quantities with the independently owned catalog and stock capabilities

        var rows = new List<StationeryProduct>();

        foreach (var product in catalog.Products(connection, null, scope, search))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var key = new StockKey(scope, product.ProductId);

            rows.Add(
                new(
                product.ProductId,
                product.Sku,
                product.Name,
                product.Unit,
                stock.Balance(
                connection,
                null,
                key) / 1000m,
                stock.Available(
                connection,
                null,
                key) / 1000m,
                product.ReorderQuantityScaled / 1000m,
                product.Revision,
                product.Active));
        }

        return rows.AsReadOnly();

        #endregion
    }

    internal static Result<StationeryMovement> Move(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string scope,
        string operation,
        string productId,
        decimal quantity,
        string reference,
        bool issue,
        CatalogCapability catalog,
        StockCapability stock)
    {
        #region Apply stationery unit policy and one atomic stock movement

        if (reference.IsNullOrEmpty())
            return Result<StationeryMovement>.ValidationError("Enter a movement reference.");

        var product = catalog.Product(connection, transaction, scope, productId);

        if (product is null)
            return Result<StationeryMovement>.NotFoundError("Stationery product not found.");

        var whole = product.Unit.ToLowerInvariant() is not ("m" or "kg" or "g" or "litre");
        var scaled = quantity.QuantityScaled(whole);

        if (scaled.IsError)
            return Result<StationeryMovement>.FromError(scaled);

        var adjusted = stock.Adjust(
            connection,
            transaction,
            new(scope, productId),
            issue ? -scaled.Data.Value : scaled.Data.Value,
            issue ? "Dispatch" : "Receive",
            operation);

        return adjusted.IsSuccess
            ? Result<StationeryMovement>.Success(
                new(
                operation,
                productId,
                reference.Trim(),
                quantity,
                adjusted.Data.QuantityScaled / 1000m),
                issue ? "Stationery stock issued." : "Stationery stock received.")
            : Result<StationeryMovement>.FromError(adjusted);

        #endregion
    }
}
