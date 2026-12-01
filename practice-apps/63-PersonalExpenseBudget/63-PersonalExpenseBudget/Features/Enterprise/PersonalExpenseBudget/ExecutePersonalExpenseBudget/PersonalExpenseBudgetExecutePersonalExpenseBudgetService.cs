namespace PersonalExpenseBudget.Features.Enterprise.PersonalExpenseBudget;

public sealed class PersonalExpenseBudgetExecutePersonalExpenseBudgetService
{
    private readonly PersonalExpenseBudgetTask _task;

    public PersonalExpenseBudgetExecutePersonalExpenseBudgetService(PersonalExpenseBudgetTask task)
    {
        _task = task;
    }

    public Result<ExecutePersonalExpenseBudgetResponse> ExecutePersonalExpenseBudget(ExecutePersonalExpenseBudgetRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
