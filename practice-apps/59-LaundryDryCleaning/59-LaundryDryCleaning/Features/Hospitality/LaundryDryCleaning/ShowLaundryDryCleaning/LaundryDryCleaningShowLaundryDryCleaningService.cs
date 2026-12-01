using LaundryDryCleaning.Shared.Database;

namespace LaundryDryCleaning.Features.Hospitality.LaundryDryCleaning;

public sealed class LaundryDryCleaningShowLaundryDryCleaningService
{
    private readonly LaundryDryCleaningDatabase _database;

    public LaundryDryCleaningShowLaundryDryCleaningService(LaundryDryCleaningDatabase database)
    {
        _database = database;
    }

    public Result<ShowLaundryDryCleaningResponse> ShowLaundryDryCleaning(ShowLaundryDryCleaningRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<LaundryDryCleaningRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new LaundryDryCleaningRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowLaundryDryCleaningResponse>.Success(new ShowLaundryDryCleaningResponse(records));
    }
}
