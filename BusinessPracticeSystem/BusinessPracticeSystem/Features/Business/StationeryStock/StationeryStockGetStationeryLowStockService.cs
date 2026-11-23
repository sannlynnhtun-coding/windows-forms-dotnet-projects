using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public sealed class StationeryStockGetStationeryLowStockService(
    PracticeDatabase database,
    CatalogCapability catalog,
    StockCapability stock)
{
    public Result<GetStationeryLowStockResponse> GetStationeryLowStock(
        GetStationeryLowStockRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the GetStationeryLowStock action

        if (request.ScopeId != database.Context.Scope(14))
            return Result<GetStationeryLowStockResponse>.InvalidDataError("Choose the stationery practice title.");

        return database.Read(
            connection =>
        {
            var rows = StationeryPolicy.Read(connection, request.ScopeId, "", catalog, stock, cancellationToken);

            return Result<GetStationeryLowStockResponse>.Success(
                new(
                rows.Where(row => row.LowStock).ToList().AsReadOnly()),
                "Stationery stock loaded.");
        },
            cancellationToken);

        #endregion
    }
}
