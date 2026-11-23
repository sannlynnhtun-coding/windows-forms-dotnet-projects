using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public sealed class StationeryStockSetStationeryReorderLevelService(
    PracticeDatabase database,
    OperationLedger ledger,
    CatalogCapability catalog)
{
    public Result<SetStationeryReorderLevelResponse> SetStationeryReorderLevel(
        SetStationeryReorderLevelRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the SetStationeryReorderLevel action

        if (request.ScopeId != database.Context.Scope(14))
            return Result<SetStationeryReorderLevelResponse>.InvalidDataError("Choose the stationery practice title.");

        return ledger.Write(
            request.ScopeId,
            request.OperationId,
            nameof(SetStationeryReorderLevel),
            request,
            (
            connection,
            transaction) =>
        {
            if (request.ReorderLevel < 0)
                return Result<SetStationeryReorderLevelResponse>.ValidationError("Reorder level cannot be negative.");

            var scaled = request.ReorderLevel == 0 ? Result<BusinessPracticeSystem.Shared.Money.ScaledValue>.Success(
                new(
                0)) : request.ReorderLevel.QuantityScaled(
                false);

            if (scaled.IsError)
                return Result<SetStationeryReorderLevelResponse>.FromError(scaled);

            var product = catalog.Product(connection, transaction, request.ScopeId, request.ProductId);

            if (product is null)
                return Result<SetStationeryReorderLevelResponse>.NotFoundError("Stationery product not found.");

            if (product.Revision != request.ExpectedRevision)
                return Result<SetStationeryReorderLevelResponse>.InvalidDataError(
                    "Product changed. Refresh and confirm its current reorder level before saving.");

            var revision = checked(product.Revision + 1);

            connection.Apply(
                transaction,
                "UPDATE Product SET ReorderQuantityScaled=@level,Revision=@revision WHERE ScopeId=@s AND ProductId=@p",
                ("@level", scaled.Data.Value),
                ("@revision", revision),
                ("@s", request.ScopeId),
                ("@p", request.ProductId));

            return Result<SetStationeryReorderLevelResponse>.Success(
                new(
                request.ProductId,
                request.ReorderLevel,
                revision),
                "Reorder level saved.");
        },
            cancellationToken);

        #endregion
    }
}
