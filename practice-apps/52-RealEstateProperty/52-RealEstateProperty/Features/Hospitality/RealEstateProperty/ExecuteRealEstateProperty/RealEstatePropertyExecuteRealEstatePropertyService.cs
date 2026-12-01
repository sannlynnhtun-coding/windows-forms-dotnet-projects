namespace RealEstateProperty.Features.Hospitality.RealEstateProperty;

public sealed class RealEstatePropertyExecuteRealEstatePropertyService
{
    private readonly RealEstatePropertyTask _task;

    public RealEstatePropertyExecuteRealEstatePropertyService(RealEstatePropertyTask task)
    {
        _task = task;
    }

    public Result<ExecuteRealEstatePropertyResponse> ExecuteRealEstateProperty(ExecuteRealEstatePropertyRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
