using HangmanWordGuessing.Shared.Database;

namespace HangmanWordGuessing.Features.Games.HangmanWordGuessing;

public sealed class HangmanWordGuessingShowHangmanWordGuessingService
{
    private readonly HangmanWordGuessingDatabase _database;

    public HangmanWordGuessingShowHangmanWordGuessingService(HangmanWordGuessingDatabase database)
    {
        _database = database;
    }

    public Result<ShowHangmanWordGuessingResponse> ShowHangmanWordGuessing(ShowHangmanWordGuessingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<HangmanWordGuessingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new HangmanWordGuessingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowHangmanWordGuessingResponse>.Success(new ShowHangmanWordGuessingResponse(records));
    }
}
