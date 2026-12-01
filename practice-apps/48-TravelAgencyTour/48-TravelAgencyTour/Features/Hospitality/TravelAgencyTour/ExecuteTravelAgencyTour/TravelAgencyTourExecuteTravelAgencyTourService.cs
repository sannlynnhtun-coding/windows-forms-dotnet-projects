namespace TravelAgencyTour.Features.Hospitality.TravelAgencyTour;

public sealed class TravelAgencyTourExecuteTravelAgencyTourService
{
    private readonly TravelAgencyTourTask _task;

    public TravelAgencyTourExecuteTravelAgencyTourService(TravelAgencyTourTask task)
    {
        _task = task;
    }

    public Result<ExecuteTravelAgencyTourResponse> ExecuteTravelAgencyTour(ExecuteTravelAgencyTourRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
