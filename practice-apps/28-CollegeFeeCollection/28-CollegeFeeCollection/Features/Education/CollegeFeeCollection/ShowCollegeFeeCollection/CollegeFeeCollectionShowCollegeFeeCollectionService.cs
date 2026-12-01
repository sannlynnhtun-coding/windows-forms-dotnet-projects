using CollegeFeeCollection.Shared.Database;

namespace CollegeFeeCollection.Features.Education.CollegeFeeCollection;

public sealed class CollegeFeeCollectionShowCollegeFeeCollectionService
{
    private readonly CollegeFeeCollectionDatabase _database;

    public CollegeFeeCollectionShowCollegeFeeCollectionService(CollegeFeeCollectionDatabase database)
    {
        _database = database;
    }

    public Result<ShowCollegeFeeCollectionResponse> ShowCollegeFeeCollection(ShowCollegeFeeCollectionRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<CollegeFeeCollectionRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new CollegeFeeCollectionRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowCollegeFeeCollectionResponse>.Success(new ShowCollegeFeeCollectionResponse(records));
    }
}
