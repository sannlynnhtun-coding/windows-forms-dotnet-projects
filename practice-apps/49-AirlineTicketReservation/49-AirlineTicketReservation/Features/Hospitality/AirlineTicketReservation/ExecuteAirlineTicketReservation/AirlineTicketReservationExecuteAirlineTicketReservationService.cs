namespace AirlineTicketReservation.Features.Hospitality.AirlineTicketReservation;

public sealed class AirlineTicketReservationExecuteAirlineTicketReservationService
{
    private readonly AirlineTicketReservationTask _task;

    public AirlineTicketReservationExecuteAirlineTicketReservationService(AirlineTicketReservationTask task)
    {
        _task = task;
    }

    public Result<ExecuteAirlineTicketReservationResponse> ExecuteAirlineTicketReservation(ExecuteAirlineTicketReservationRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
