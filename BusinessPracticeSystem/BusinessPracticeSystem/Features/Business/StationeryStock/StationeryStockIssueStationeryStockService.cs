using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public sealed class StationeryStockIssueStationeryStockService(
    PracticeDatabase database,
    OperationLedger ledger,
    CatalogCapability catalog,
    StockCapability stock)
{
    public Result<IssueStationeryStockResponse> IssueStationeryStock(
        IssueStationeryStockRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the IssueStationeryStock action

        if (request.ScopeId != database.Context.Scope(14))
            return Result<IssueStationeryStockResponse>.InvalidDataError("Choose the stationery practice title.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(IssueStationeryStock),
            request,
            (
            connection,
            transaction) =>
        {
            var moved = StationeryPolicy.Move(
                connection,
                transaction,
                request.ScopeId,
                request.OperationId,
                request.ProductId,
                request.Quantity,
                request.Reference,
                true,
                catalog,
                stock);

            return moved.IsSuccess ? Result<IssueStationeryStockResponse>.Success(new(moved.Data), moved.Message) : Result<IssueStationeryStockResponse>.FromError(
                moved);
        },
            cancellationToken);

        #endregion
    }
}
