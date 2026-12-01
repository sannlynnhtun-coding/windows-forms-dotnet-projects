namespace ParkingLotSlot.Features.Hospitality.ParkingLotSlot;

public sealed class ParkingLotSlotExecuteParkingLotSlotService
{
    private readonly ParkingLotSlotTask _task;

    public ParkingLotSlotExecuteParkingLotSlotService(ParkingLotSlotTask task)
    {
        _task = task;
    }

    public Result<ExecuteParkingLotSlotResponse> ExecuteParkingLotSlot(ExecuteParkingLotSlotRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
