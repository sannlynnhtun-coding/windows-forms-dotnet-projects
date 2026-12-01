using RealEstateProperty.Shared.Database;

namespace RealEstateProperty.Features.Hospitality.RealEstateProperty;

public sealed class RealEstatePropertyShowRealEstatePropertyService
{
    private readonly RealEstatePropertyDatabase _database;

    public RealEstatePropertyShowRealEstatePropertyService(RealEstatePropertyDatabase database)
    {
        _database = database;
    }

    public Result<ShowRealEstatePropertyResponse> ShowRealEstateProperty(ShowRealEstatePropertyRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<RealEstatePropertyRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new RealEstatePropertyRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowRealEstatePropertyResponse>.Success(new ShowRealEstatePropertyResponse(records));
    }
}
