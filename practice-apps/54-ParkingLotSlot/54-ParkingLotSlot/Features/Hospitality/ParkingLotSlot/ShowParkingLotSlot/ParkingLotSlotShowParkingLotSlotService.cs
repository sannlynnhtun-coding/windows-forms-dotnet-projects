using ParkingLotSlot.Shared.Database;

namespace ParkingLotSlot.Features.Hospitality.ParkingLotSlot;

public sealed class ParkingLotSlotShowParkingLotSlotService
{
    private readonly ParkingLotSlotDatabase _database;

    public ParkingLotSlotShowParkingLotSlotService(ParkingLotSlotDatabase database)
    {
        _database = database;
    }

    public Result<ShowParkingLotSlotResponse> ShowParkingLotSlot(ShowParkingLotSlotRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ParkingLotSlotRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ParkingLotSlotRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowParkingLotSlotResponse>.Success(new ShowParkingLotSlotResponse(records));
    }
}
