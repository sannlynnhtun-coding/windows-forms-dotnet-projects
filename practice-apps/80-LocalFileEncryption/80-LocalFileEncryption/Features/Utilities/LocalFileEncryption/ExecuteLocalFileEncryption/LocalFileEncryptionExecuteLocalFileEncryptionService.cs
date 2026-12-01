namespace LocalFileEncryption.Features.Utilities.LocalFileEncryption;

public sealed class LocalFileEncryptionExecuteLocalFileEncryptionService
{
    private readonly LocalFileEncryptionTask _task;

    public LocalFileEncryptionExecuteLocalFileEncryptionService(LocalFileEncryptionTask task)
    {
        _task = task;
    }

    public Result<ExecuteLocalFileEncryptionResponse> ExecuteLocalFileEncryption(ExecuteLocalFileEncryptionRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
