using CarRentalFleet.Shared.Database;

namespace CarRentalFleet.Features.Hospitality.CarRentalFleet;

public sealed class CarRentalFleetShowCarRentalFleetService
{
    private readonly CarRentalFleetDatabase _database;

    public CarRentalFleetShowCarRentalFleetService(CarRentalFleetDatabase database)
    {
        _database = database;
    }

    public Result<ShowCarRentalFleetResponse> ShowCarRentalFleet(ShowCarRentalFleetRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<CarRentalFleetRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new CarRentalFleetRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowCarRentalFleetResponse>.Success(new ShowCarRentalFleetResponse(records));
    }
}
