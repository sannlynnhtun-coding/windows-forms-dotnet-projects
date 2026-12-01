using ApartmentTenantRent.Shared.Database;

namespace ApartmentTenantRent.Features.Hospitality.ApartmentTenantRent;

public sealed class ApartmentTenantRentShowApartmentTenantRentService
{
    private readonly ApartmentTenantRentDatabase _database;

    public ApartmentTenantRentShowApartmentTenantRentService(ApartmentTenantRentDatabase database)
    {
        _database = database;
    }

    public Result<ShowApartmentTenantRentResponse> ShowApartmentTenantRent(ShowApartmentTenantRentRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ApartmentTenantRentRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ApartmentTenantRentRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowApartmentTenantRentResponse>.Success(new ShowApartmentTenantRentResponse(records));
    }
}
