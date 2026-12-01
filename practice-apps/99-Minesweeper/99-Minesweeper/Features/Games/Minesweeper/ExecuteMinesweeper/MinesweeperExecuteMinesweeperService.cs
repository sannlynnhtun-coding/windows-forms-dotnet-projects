namespace Minesweeper.Features.Games.Minesweeper;

public sealed class MinesweeperExecuteMinesweeperService
{
    private readonly MinesweeperTask _task;

    public MinesweeperExecuteMinesweeperService(MinesweeperTask task)
    {
        _task = task;
    }

    public Result<ExecuteMinesweeperResponse> ExecuteMinesweeper(ExecuteMinesweeperRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
