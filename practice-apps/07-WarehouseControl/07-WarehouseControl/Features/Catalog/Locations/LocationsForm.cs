namespace WarehouseControl.Features.Catalog.Locations;

public sealed class LocationsForm(LocationsShowLocationsService show, LocationsSaveLocationService save)
    : DirectoryForm(
        "Locations",
        "location",
        "Maintain the dock and storage bins used in stock movements.",
        products: false)
{
    protected override Result<IReadOnlyList<DirectoryRow>> ReadDirectory()
    {
        var result = show.ShowLocations();

        if (result.Data is not { } entries)
            return Result<IReadOnlyList<DirectoryRow>>.Failure(result.Error!.Code, result.Error.Reason);

        return Result<IReadOnlyList<DirectoryRow>>.Success(
            entries
            .Select(
            entry =>
            new DirectoryRow(entry.Code, entry.Name, 0, entry.OnHand, entry.Active))
            .ToArray());
    }

    protected override Result<string> SaveRecord(bool isNew, string code, string name, string threshold, bool active) =>
        save.SaveLocation(new(isNew, code, name, active));
}
