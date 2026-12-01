namespace CinemaTicketSeat.Features.Hospitality.CinemaTicketSeat;

public sealed class CinemaTicketSeatExecuteCinemaTicketSeatService
{
    private readonly CinemaTicketSeatTask _task;

    public CinemaTicketSeatExecuteCinemaTicketSeatService(CinemaTicketSeatTask task)
    {
        _task = task;
    }

    public Result<ExecuteCinemaTicketSeatResponse> ExecuteCinemaTicketSeat(ExecuteCinemaTicketSeatRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
