namespace PingPongAI.Features.Games.PingPongAI;

public sealed class PingPongAIExecutePingPongAIService
{
    private readonly PingPongAITask _task;

    public PingPongAIExecutePingPongAIService(PingPongAITask task)
    {
        _task = task;
    }

    public Result<ExecutePingPongAIResponse> ExecutePingPongAI(ExecutePingPongAIRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
