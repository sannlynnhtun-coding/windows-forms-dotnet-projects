using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

public sealed class HardwareBillingCompleteHardwareSaleService(
    PracticeDatabase database,
    OperationLedger ledger,
    CatalogCapability catalog,
    SalePosting posting)
{
    public Result<CompleteHardwareSaleResponse> CompleteHardwareSale(
        CompleteHardwareSaleRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the CompleteHardwareSale action

        if (request.ScopeId != database.Context.Scope(10))
            return Result<CompleteHardwareSaleResponse>.InvalidDataError("Choose the hardware practice scope.");

        if (request.Lines is null || request.Lines.Count == 0)
            return Result<CompleteHardwareSaleResponse>.ValidationError("Add hardware items before payment.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(CompleteHardwareSale),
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
                    return Result<CompleteHardwareSaleResponse>.NotFoundError("Hardware item not found.");

                lines.Add(
                    new(
                    new(request.ScopeId, item.ProductId),
                    item.PriceRevision,
                    item.Quantity,
                    product.Unit is not ("m" or "kg" or "g" or "litre")));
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

            return result.IsSuccess ? Result<CompleteHardwareSaleResponse>.Success(new(result.Data), result.Message)
                : Result<CompleteHardwareSaleResponse>.FromError(result);
        },
            cancellationToken);

        #endregion
    }
}
