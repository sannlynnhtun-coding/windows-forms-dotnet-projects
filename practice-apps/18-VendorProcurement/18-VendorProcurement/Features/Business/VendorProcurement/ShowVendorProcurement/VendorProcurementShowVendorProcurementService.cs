using VendorProcurement.Shared.Database;

namespace VendorProcurement.Features.Business.VendorProcurement;

public sealed class VendorProcurementShowVendorProcurementService
{
    private readonly VendorProcurementDatabase _database;

    public VendorProcurementShowVendorProcurementService(VendorProcurementDatabase database)
    {
        _database = database;
    }

    public Result<ShowVendorProcurementResponse> ShowVendorProcurement(ShowVendorProcurementRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<VendorProcurementItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new VendorProcurementItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowVendorProcurementResponse>.Success(new ShowVendorProcurementResponse(items));
    }
}
