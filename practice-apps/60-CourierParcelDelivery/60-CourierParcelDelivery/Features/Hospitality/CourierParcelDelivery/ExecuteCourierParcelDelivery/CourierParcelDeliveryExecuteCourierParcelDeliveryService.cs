namespace CourierParcelDelivery.Features.Hospitality.CourierParcelDelivery;

public sealed class CourierParcelDeliveryExecuteCourierParcelDeliveryService
{
    private readonly CourierParcelDeliveryTask _task;

    public CourierParcelDeliveryExecuteCourierParcelDeliveryService(CourierParcelDeliveryTask task)
    {
        _task = task;
    }

    public Result<ExecuteCourierParcelDeliveryResponse> ExecuteCourierParcelDelivery(ExecuteCourierParcelDeliveryRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
