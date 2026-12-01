using PingPongAI.Shared.Database;

namespace PingPongAI.Features.Games.PingPongAI;

public sealed class PingPongAIShowPingPongAIService
{
    private readonly PingPongAIDatabase _database;

    public PingPongAIShowPingPongAIService(PingPongAIDatabase database)
    {
        _database = database;
    }

    public Result<ShowPingPongAIResponse> ShowPingPongAI(ShowPingPongAIRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<PingPongAIRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new PingPongAIRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowPingPongAIResponse>.Success(new ShowPingPongAIResponse(records));
    }
}
