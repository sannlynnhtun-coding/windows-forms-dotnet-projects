using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutCompleteSupermarketSaleService(
    PracticeDatabase database,
    OperationLedger ledger,
    CatalogCapability catalog,
    SalePosting posting)
{
    public Result<CompleteSupermarketSaleResponse> CompleteSupermarketSale(
        CompleteSupermarketSaleRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the CompleteSupermarketSale action

        if (request.ScopeId != database.Context.Scope(1))
            return Result<CompleteSupermarketSaleResponse>.InvalidDataError("Select the supermarket practice scope.");

        if (request.Lines is null || request.Lines.Count is < 1 or > 100)
            return Result<CompleteSupermarketSaleResponse>.ValidationError("Add between one and 100 cart lines.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(CompleteSupermarketSale),
            request,
            (
            connection,
            transaction) =>
        {
            var lines = new List<PostingLine>();

            foreach (var item in request.Lines)
            {
                var product = catalog.Product(connection, transaction, request.ScopeId, item.ProductId);

                if (product is null)
                    return Result<CompleteSupermarketSaleResponse>.NotFoundError("A cart product is unavailable.");

                lines.Add(
                    new(
                    new(request.ScopeId, item.ProductId),
                    item.PriceRevision,
                    item.Quantity,
                    product.Unit is not ("kg" or "g" or "litre" or "m")));
            }

            var result = posting.Post(
                connection,
                transaction,
                new(
                request.ScopeId,
                request.OperationId,
                request.BusinessDate,
                request.TaxRate,
                request.Tender,
                lines),
                database.Checkpoint);

            return result.IsSuccess
                ? Result<CompleteSupermarketSaleResponse>.Success(
                    new(SupermarketReceiptStore.Present(result.Data)),
                    result.Message)
                : Result<CompleteSupermarketSaleResponse>.FromError(result);
        },
            cancellationToken);

        #endregion
    }
}
