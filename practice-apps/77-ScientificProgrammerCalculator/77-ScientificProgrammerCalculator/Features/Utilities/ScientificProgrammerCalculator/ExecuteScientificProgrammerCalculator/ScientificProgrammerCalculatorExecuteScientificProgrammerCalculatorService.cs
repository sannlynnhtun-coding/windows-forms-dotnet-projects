namespace ScientificProgrammerCalculator.Features.Utilities.ScientificProgrammerCalculator;

public sealed class ScientificProgrammerCalculatorExecuteScientificProgrammerCalculatorService
{
    private readonly ScientificProgrammerCalculatorTask _task;

    public ScientificProgrammerCalculatorExecuteScientificProgrammerCalculatorService(ScientificProgrammerCalculatorTask task)
    {
        _task = task;
    }

    public Result<ExecuteScientificProgrammerCalculatorResponse> ExecuteScientificProgrammerCalculator(ExecuteScientificProgrammerCalculatorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
