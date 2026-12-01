namespace AutomatedExamQuiz.Features.Education.AutomatedExamQuiz;

public sealed class AutomatedExamQuizExecuteAutomatedExamQuizService
{
    private readonly AutomatedExamQuizTask _task;

    public AutomatedExamQuizExecuteAutomatedExamQuizService(AutomatedExamQuizTask task)
    {
        _task = task;
    }

    public Result<ExecuteAutomatedExamQuizResponse> ExecuteAutomatedExamQuiz(ExecuteAutomatedExamQuizRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
