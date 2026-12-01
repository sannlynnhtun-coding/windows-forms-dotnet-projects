namespace MeetingRoomBooking.Features.Enterprise.MeetingRoomBooking;

public sealed class MeetingRoomBookingExecuteMeetingRoomBookingService
{
    private readonly MeetingRoomBookingTask _task;

    public MeetingRoomBookingExecuteMeetingRoomBookingService(MeetingRoomBookingTask task)
    {
        _task = task;
    }

    public Result<ExecuteMeetingRoomBookingResponse> ExecuteMeetingRoomBooking(ExecuteMeetingRoomBookingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
