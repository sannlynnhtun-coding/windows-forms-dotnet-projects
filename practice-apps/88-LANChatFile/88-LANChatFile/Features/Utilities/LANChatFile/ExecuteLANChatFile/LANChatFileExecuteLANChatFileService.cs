namespace LANChatFile.Features.Utilities.LANChatFile;

public sealed class LANChatFileExecuteLANChatFileService
{
    private readonly LANChatFileTask _task;

    public LANChatFileExecuteLANChatFileService(LANChatFileTask task)
    {
        _task = task;
    }

    public Result<ExecuteLANChatFileResponse> ExecuteLANChatFile(ExecuteLANChatFileRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
