using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutShowSupermarketCheckoutService(
    PracticeDatabase database,
    CatalogCapability catalog,
    SalePosting posting)
{
    public Result<ShowSupermarketCheckoutResponse> ShowSupermarketCheckout(
        ShowSupermarketCheckoutRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ShowSupermarketCheckout action

        if (request.ScopeId != database.Context.Scope(1))
            return Result<ShowSupermarketCheckoutResponse>.InvalidDataError("Select the supermarket practice scope.");

        return database.Read(
            connection =>
        {
            using var currencyQuery = connection.Command(
                null,
                "SELECT Currency FROM Scope WHERE ScopeId=@s",
                ("@s", request.ScopeId));
            var currency = currencyQuery.ExecuteScalar() as string;

            if (currency is null)
                return Result<ShowSupermarketCheckoutResponse>.NotFoundError(
                    "Create the synthetic practice data first.");

            var products = catalog
                .Products(connection, null, request.ScopeId, activeOnly: true)
                .Select(
                    product => new SupermarketProduct(
                    product.ProductId,
                    product.Sku,
                    product.Name,
                    product.Unit,
                    product.UnitPriceScaled / 10000m,
                    product.Revision,
                    product.QuantityScaled / 1000m))
                .ToArray();
            var receipts = SupermarketReceiptStore.Recent(connection, request.ScopeId, posting);

            return Result<ShowSupermarketCheckoutResponse>.Success(new(currency, products, receipts));
        },
            cancellationToken);

        #endregion
    }
}
