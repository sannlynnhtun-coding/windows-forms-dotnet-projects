namespace HotelRoomReservation.Features.Hospitality.HotelRoomReservation;

public sealed class HotelRoomReservationExecuteHotelRoomReservationService
{
    private readonly HotelRoomReservationTask _task;

    public HotelRoomReservationExecuteHotelRoomReservationService(HotelRoomReservationTask task)
    {
        _task = task;
    }

    public Result<ExecuteHotelRoomReservationResponse> ExecuteHotelRoomReservation(ExecuteHotelRoomReservationRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
