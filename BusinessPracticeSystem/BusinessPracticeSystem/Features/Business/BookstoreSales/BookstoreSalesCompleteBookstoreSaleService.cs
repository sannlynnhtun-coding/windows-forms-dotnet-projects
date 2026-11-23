using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public sealed class BookstoreSalesCompleteBookstoreSaleService(
    PracticeDatabase database,
    OperationLedger ledger,
    SalePosting posting)
{
    public Result<CompleteBookstoreSaleResponse> CompleteBookstoreSale(
        CompleteBookstoreSaleRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the CompleteBookstoreSale action

        if (request.ScopeId != database.Context.Scope(12))
            return Result<CompleteBookstoreSaleResponse>.InvalidDataError("Select the bookstore practice title.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(CompleteBookstoreSale),
            request,
            (
            connection,
            transaction) =>
        {
            if (request.Lines is null || request.Lines.Count is < 1 or > 100)
                return Result<CompleteBookstoreSaleResponse>.ValidationError(
                    "Add 1-100 book lines before recording payment.");

            foreach (var line in request.Lines)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (line is null || !BookstoreRecords.Exists(connection, transaction, request.ScopeId, line.ProductId))
                    return Result<CompleteBookstoreSaleResponse>.NotFoundError(
                        "A cart book is missing its bookstore metadata. Refresh the catalog.");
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
                request
                    .Lines
                    .Select(
                    line => new PostingLine(
                    new(request.ScopeId, line.ProductId),
                    line.PriceRevision,
                    line.Quantity,
                    true))
                    .ToArray()),
                database.Checkpoint);

            return result.IsSuccess
                ? Result<CompleteBookstoreSaleResponse>.Success(
                    new(result.Data),
                    "Book sale recorded. Saved receipt is available after restart.")
                : Result<CompleteBookstoreSaleResponse>.FromError(result);
        },
            cancellationToken);

        #endregion
    }
}
