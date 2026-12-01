using MP3MediaPlayer.Shared.Database;

namespace MP3MediaPlayer.Features.Utilities.MP3MediaPlayer;

public sealed class MP3MediaPlayerShowMP3MediaPlayerService
{
    private readonly MP3MediaPlayerDatabase _database;

    public MP3MediaPlayerShowMP3MediaPlayerService(MP3MediaPlayerDatabase database)
    {
        _database = database;
    }

    public Result<ShowMP3MediaPlayerResponse> ShowMP3MediaPlayer(ShowMP3MediaPlayerRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<MP3MediaPlayerRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new MP3MediaPlayerRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowMP3MediaPlayerResponse>.Success(new ShowMP3MediaPlayerResponse(records));
    }
}
