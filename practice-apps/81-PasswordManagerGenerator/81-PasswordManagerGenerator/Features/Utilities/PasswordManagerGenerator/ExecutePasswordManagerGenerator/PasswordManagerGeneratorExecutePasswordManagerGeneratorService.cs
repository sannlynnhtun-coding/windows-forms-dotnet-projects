namespace PasswordManagerGenerator.Features.Utilities.PasswordManagerGenerator;

public sealed class PasswordManagerGeneratorExecutePasswordManagerGeneratorService
{
    private readonly PasswordManagerGeneratorTask _task;

    public PasswordManagerGeneratorExecutePasswordManagerGeneratorService(PasswordManagerGeneratorTask task)
    {
        _task = task;
    }

    public Result<ExecutePasswordManagerGeneratorResponse> ExecutePasswordManagerGenerator(ExecutePasswordManagerGeneratorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
