using FlappyBird.Shared.Database;

namespace FlappyBird.Features.Games.FlappyBird;

public sealed class FlappyBirdShowFlappyBirdService
{
    private readonly FlappyBirdDatabase _database;

    public FlappyBirdShowFlappyBirdService(FlappyBirdDatabase database)
    {
        _database = database;
    }

    public Result<ShowFlappyBirdResponse> ShowFlappyBird(ShowFlappyBirdRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<FlappyBirdRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new FlappyBirdRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowFlappyBirdResponse>.Success(new ShowFlappyBirdResponse(records));
    }
}
