namespace CarRentalFleet.Features.Hospitality.CarRentalFleet;

public sealed class CarRentalFleetExecuteCarRentalFleetService
{
    private readonly CarRentalFleetTask _task;

    public CarRentalFleetExecuteCarRentalFleetService(CarRentalFleetTask task)
    {
        _task = task;
    }

    public Result<ExecuteCarRentalFleetResponse> ExecuteCarRentalFleet(ExecuteCarRentalFleetRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
