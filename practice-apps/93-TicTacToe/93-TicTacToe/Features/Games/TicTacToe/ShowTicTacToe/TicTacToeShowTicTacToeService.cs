using TicTacToe.Shared.Database;

namespace TicTacToe.Features.Games.TicTacToe;

public sealed class TicTacToeShowTicTacToeService
{
    private readonly TicTacToeDatabase _database;

    public TicTacToeShowTicTacToeService(TicTacToeDatabase database)
    {
        _database = database;
    }

    public Result<ShowTicTacToeResponse> ShowTicTacToe(ShowTicTacToeRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<TicTacToeRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new TicTacToeRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowTicTacToeResponse>.Success(new ShowTicTacToeResponse(records));
    }
}
