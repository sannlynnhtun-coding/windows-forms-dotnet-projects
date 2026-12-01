namespace BusTicketBooking.Features.Hospitality.BusTicketBooking;

public sealed class BusTicketBookingExecuteBusTicketBookingService
{
    private readonly BusTicketBookingTask _task;

    public BusTicketBookingExecuteBusTicketBookingService(BusTicketBookingTask task)
    {
        _task = task;
    }

    public Result<ExecuteBusTicketBookingResponse> ExecuteBusTicketBooking(ExecuteBusTicketBookingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
