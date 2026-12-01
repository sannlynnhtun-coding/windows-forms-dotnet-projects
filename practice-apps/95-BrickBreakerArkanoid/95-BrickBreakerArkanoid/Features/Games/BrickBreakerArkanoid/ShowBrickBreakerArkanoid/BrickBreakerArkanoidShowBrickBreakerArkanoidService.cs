using BrickBreakerArkanoid.Shared.Database;

namespace BrickBreakerArkanoid.Features.Games.BrickBreakerArkanoid;

public sealed class BrickBreakerArkanoidShowBrickBreakerArkanoidService
{
    private readonly BrickBreakerArkanoidDatabase _database;

    public BrickBreakerArkanoidShowBrickBreakerArkanoidService(BrickBreakerArkanoidDatabase database)
    {
        _database = database;
    }

    public Result<ShowBrickBreakerArkanoidResponse> ShowBrickBreakerArkanoid(ShowBrickBreakerArkanoidRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<BrickBreakerArkanoidRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new BrickBreakerArkanoidRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBrickBreakerArkanoidResponse>.Success(new ShowBrickBreakerArkanoidResponse(records));
    }
}
