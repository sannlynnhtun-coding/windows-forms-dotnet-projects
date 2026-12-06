namespace WarehouseControl.Features.Catalog.Locations;

public sealed class LocationsShowLocationsService(InventoryCatalog catalog, WarehouseSession session)
{
    public Result<IReadOnlyList<WarehouseLocation>> ShowLocations()
    {
        if (!session.IsManager)
            return Result<IReadOnlyList<WarehouseLocation>>.Failure("ROLE", "Only Managers can maintain locations.");

        var result = catalog.Read();

        if (result.Data is not { } stock)
            return Result<IReadOnlyList<WarehouseLocation>>.Failure(result.Error!.Code, result.Error.Reason);

        return Result<IReadOnlyList<WarehouseLocation>>.Success(stock.Locations);
    }
}
