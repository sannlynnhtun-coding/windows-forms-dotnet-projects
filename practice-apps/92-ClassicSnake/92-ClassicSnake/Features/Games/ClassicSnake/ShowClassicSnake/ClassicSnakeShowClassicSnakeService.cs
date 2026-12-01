using ClassicSnake.Shared.Database;

namespace ClassicSnake.Features.Games.ClassicSnake;

public sealed class ClassicSnakeShowClassicSnakeService
{
    private readonly ClassicSnakeDatabase _database;

    public ClassicSnakeShowClassicSnakeService(ClassicSnakeDatabase database)
    {
        _database = database;
    }

    public Result<ShowClassicSnakeResponse> ShowClassicSnake(ShowClassicSnakeRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ClassicSnakeRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ClassicSnakeRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowClassicSnakeResponse>.Success(new ShowClassicSnakeResponse(records));
    }
}
