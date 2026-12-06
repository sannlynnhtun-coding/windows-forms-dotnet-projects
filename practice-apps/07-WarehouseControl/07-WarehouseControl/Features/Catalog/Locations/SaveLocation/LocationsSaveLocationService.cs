namespace WarehouseControl.Features.Catalog.Locations;

public sealed class LocationsSaveLocationService(WarehouseControlDatabase database, WarehouseSession session)
{
    public Result<string> SaveLocation(SaveLocationRequest request)
    {
        #region Validate the location and reject deactivation while stocked

        if (!session.IsManager)
            return Result<string>.Failure("ROLE", "Only Managers can maintain locations.");

        var code = WarehouseRules.Normalize(request.Code);
        var name = request.Name.Trim();

        if (!WarehouseRules.IsCode(code) || name.Length is < 1 or > 60)
            return Result<string>.Failure("LOCATION", "Enter a valid bin code and location description.");

        using var connection = database.Open();
        using var transaction = WarehouseControlDatabase.BeginWarehouseWrite(connection);
        var location = InventoryCatalog.ReadLocations(connection, transaction).SingleOrDefault(
            entry => entry.Code == code);

        if (request.IsNew && location is not null)
            return Result<string>.Failure("DUPLICATE", "That location code already exists.");

        if (!request.IsNew && location is null)
            return Result<string>.Failure("NOT_FOUND", "That location no longer exists.");

        if (!request.Active && location is { OnHand: > 0 })
            return Result<string>.Failure(
                "HAS_STOCK",
                "Move or issue the remaining stock before deactivating this location.");

        #endregion

        #region Save location details while preserving the bin code

        var sql = request.IsNew
            ? "INSERT INTO DocklineLocation (Code,Name,Active) VALUES (@code,@name,@active)"
            : "UPDATE DocklineLocation SET Name=@name,Active=@active WHERE Code=@code";

        connection.Execute(
            TursoDb.CreateCommand(
            transaction,
            sql,
            [("code", code), ("name", name), ("active", request.Active)]));

        transaction.Commit();

        Trace.TraceInformation("SaveLocation saved {0}", code);

        return Result<string>.Success(code);

        #endregion
    }
}
