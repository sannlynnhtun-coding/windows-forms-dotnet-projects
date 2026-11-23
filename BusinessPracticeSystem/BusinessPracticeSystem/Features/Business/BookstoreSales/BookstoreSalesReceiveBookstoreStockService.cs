using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public sealed class BookstoreSalesReceiveBookstoreStockService(
    PracticeDatabase database,
    OperationLedger ledger,
    StockCapability stock)
{
    public Result<ReceiveBookstoreStockResponse> ReceiveBookstoreStock(
        ReceiveBookstoreStockRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ReceiveBookstoreStock action

        if (request.ScopeId != database.Context.Scope(12))
            return Result<ReceiveBookstoreStockResponse>.InvalidDataError("Select the bookstore practice title.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(ReceiveBookstoreStock),
            request,
            (
            connection,
            transaction) =>
        {
            var quantity = request.Quantity.QuantityScaled(true);

            if (quantity.IsError)
                return Result<ReceiveBookstoreStockResponse>.FromError(quantity);

            if (!BookstoreRecords.Exists(connection, transaction, request.ScopeId, request.ProductId))
                return Result<ReceiveBookstoreStockResponse>.NotFoundError(
                    "Save the book's title and author before receiving copies.");

            var adjusted = stock.Adjust(
                connection,
                transaction,
                new(request.ScopeId, request.ProductId),
                quantity.Data.Value,
                "Receive",
                request.OperationId);

            return adjusted.IsSuccess
                ? Result<ReceiveBookstoreStockResponse>.Success(
                    new(
                    request.ProductId,
                    adjusted.Data.QuantityScaled / 1000m,
                    request.OperationId),
                    "Book copies received.")
                : Result<ReceiveBookstoreStockResponse>.FromError(adjusted);
        },
            cancellationToken);

        #endregion
    }
}
