namespace GymFitnessClub.Features.Hospitality.GymFitnessClub;

public sealed class GymFitnessClubExecuteGymFitnessClubService
{
    private readonly GymFitnessClubTask _task;

    public GymFitnessClubExecuteGymFitnessClubService(GymFitnessClubTask task)
    {
        _task = task;
    }

    public Result<ExecuteGymFitnessClubResponse> ExecuteGymFitnessClub(ExecuteGymFitnessClubRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
