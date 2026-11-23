using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public sealed class StationeryStockReceiveStationeryStockService(
    PracticeDatabase database,
    OperationLedger ledger,
    CatalogCapability catalog,
    StockCapability stock)
{
    public Result<ReceiveStationeryStockResponse> ReceiveStationeryStock(
        ReceiveStationeryStockRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ReceiveStationeryStock action

        if (request.ScopeId != database.Context.Scope(14))
            return Result<ReceiveStationeryStockResponse>.InvalidDataError("Choose the stationery practice title.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(ReceiveStationeryStock),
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
                false,
                catalog,
                stock);

            return moved.IsSuccess ? Result<ReceiveStationeryStockResponse>.Success(new(moved.Data), moved.Message) : Result<ReceiveStationeryStockResponse>.FromError(
                moved);
        },
            cancellationToken);

        #endregion
    }
}
