using InpatientWardBed.Shared.Database;

namespace InpatientWardBed.Features.Healthcare.InpatientWardBed;

public sealed class InpatientWardBedShowInpatientWardBedService
{
    private readonly InpatientWardBedDatabase _database;

    public InpatientWardBedShowInpatientWardBedService(InpatientWardBedDatabase database)
    {
        _database = database;
    }

    public Result<ShowInpatientWardBedResponse> ShowInpatientWardBed(ShowInpatientWardBedRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<InpatientWardBedRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new InpatientWardBedRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowInpatientWardBedResponse>.Success(new ShowInpatientWardBedResponse(records));
    }
}
