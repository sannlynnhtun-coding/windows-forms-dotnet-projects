namespace SpaceInvadersJet.Features.Games.SpaceInvadersJet;

public sealed class SpaceInvadersJetExecuteSpaceInvadersJetService
{
    private readonly SpaceInvadersJetTask _task;

    public SpaceInvadersJetExecuteSpaceInvadersJetService(SpaceInvadersJetTask task)
    {
        _task = task;
    }

    public Result<ExecuteSpaceInvadersJetResponse> ExecuteSpaceInvadersJet(ExecuteSpaceInvadersJetRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
