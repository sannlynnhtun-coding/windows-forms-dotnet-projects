namespace LoanEMICalculator.Features.Enterprise.LoanEMICalculator;

public sealed class LoanEMICalculatorExecuteLoanEMICalculatorService
{
    private readonly LoanEMICalculatorTask _task;

    public LoanEMICalculatorExecuteLoanEMICalculatorService(LoanEMICalculatorTask task)
    {
        _task = task;
    }

    public Result<ExecuteLoanEMICalculatorResponse> ExecuteLoanEMICalculator(ExecuteLoanEMICalculatorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
