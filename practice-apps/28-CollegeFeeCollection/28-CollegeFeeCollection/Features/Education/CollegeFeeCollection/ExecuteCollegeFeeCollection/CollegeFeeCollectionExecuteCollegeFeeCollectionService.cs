namespace CollegeFeeCollection.Features.Education.CollegeFeeCollection;

public sealed class CollegeFeeCollectionExecuteCollegeFeeCollectionService
{
    private readonly CollegeFeeCollectionTask _task;

    public CollegeFeeCollectionExecuteCollegeFeeCollectionService(CollegeFeeCollectionTask task)
    {
        _task = task;
    }

    public Result<ExecuteCollegeFeeCollectionResponse> ExecuteCollegeFeeCollection(ExecuteCollegeFeeCollectionRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
