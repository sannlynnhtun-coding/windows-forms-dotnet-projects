namespace TicTacToe.Features.Games.TicTacToe;

public sealed class TicTacToeExecuteTicTacToeService
{
    private readonly TicTacToeTask _task;

    public TicTacToeExecuteTicTacToeService(TicTacToeTask task)
    {
        _task = task;
    }

    public Result<ExecuteTicTacToeResponse> ExecuteTicTacToe(ExecuteTicTacToeRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
