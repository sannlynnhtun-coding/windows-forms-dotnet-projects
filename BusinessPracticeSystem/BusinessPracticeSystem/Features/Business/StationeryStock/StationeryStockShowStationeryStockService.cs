using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public sealed class StationeryStockShowStationeryStockService(
    PracticeDatabase database,
    CatalogCapability catalog,
    StockCapability stock)
{
    public Result<ShowStationeryStockResponse> ShowStationeryStock(
        ShowStationeryStockRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ShowStationeryStock action

        if (request.ScopeId != database.Context.Scope(14))
            return Result<ShowStationeryStockResponse>.InvalidDataError("Choose the stationery practice title.");

        return database.Read(
            connection =>
        {
            var rows = StationeryPolicy.Read(
                connection,
                request.ScopeId,
                request.Search ?? "",
                catalog,
                stock,
                cancellationToken);

            return Result<ShowStationeryStockResponse>.Success(new(rows), "Stationery stock loaded.");
        },
            cancellationToken);

        #endregion
    }
}
