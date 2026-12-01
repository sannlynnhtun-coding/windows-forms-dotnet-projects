namespace DocumentFileArchiving.Features.Enterprise.DocumentFileArchiving;

public sealed class DocumentFileArchivingExecuteDocumentFileArchivingService
{
    private readonly DocumentFileArchivingTask _task;

    public DocumentFileArchivingExecuteDocumentFileArchivingService(DocumentFileArchivingTask task)
    {
        _task = task;
    }

    public Result<ExecuteDocumentFileArchivingResponse> ExecuteDocumentFileArchiving(ExecuteDocumentFileArchivingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
