using Minesweeper.Shared.Database;

namespace Minesweeper.Features.Games.Minesweeper;

public sealed class MinesweeperShowMinesweeperService
{
    private readonly MinesweeperDatabase _database;

    public MinesweeperShowMinesweeperService(MinesweeperDatabase database)
    {
        _database = database;
    }

    public Result<ShowMinesweeperResponse> ShowMinesweeper(ShowMinesweeperRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<MinesweeperRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new MinesweeperRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowMinesweeperResponse>.Success(new ShowMinesweeperResponse(records));
    }
}
