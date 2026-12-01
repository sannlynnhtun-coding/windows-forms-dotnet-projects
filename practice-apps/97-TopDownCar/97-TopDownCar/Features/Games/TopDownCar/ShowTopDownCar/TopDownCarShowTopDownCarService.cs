using TopDownCar.Shared.Database;

namespace TopDownCar.Features.Games.TopDownCar;

public sealed class TopDownCarShowTopDownCarService
{
    private readonly TopDownCarDatabase _database;

    public TopDownCarShowTopDownCarService(TopDownCarDatabase database)
    {
        _database = database;
    }

    public Result<ShowTopDownCarResponse> ShowTopDownCar(ShowTopDownCarRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<TopDownCarRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new TopDownCarRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowTopDownCarResponse>.Success(new ShowTopDownCarResponse(records));
    }
}
