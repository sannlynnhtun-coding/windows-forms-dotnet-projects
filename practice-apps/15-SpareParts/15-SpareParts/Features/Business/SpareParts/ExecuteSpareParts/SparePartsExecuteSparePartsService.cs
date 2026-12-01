namespace SpareParts.Features.Business.SpareParts;

public sealed class SparePartsExecuteSparePartsService
{
    private readonly SparePartsTask _task;

    public SparePartsExecuteSparePartsService(SparePartsTask task)
    {
        _task = task;
    }

    public Result<ExecuteSparePartsResponse> ExecuteSpareParts(ExecuteSparePartsRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
