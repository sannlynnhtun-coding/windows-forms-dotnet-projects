namespace UniversityCourseRegistration.Features.Education.UniversityCourseRegistration;

public sealed class UniversityCourseRegistrationExecuteUniversityCourseRegistrationService
{
    private readonly UniversityCourseRegistrationTask _task;

    public UniversityCourseRegistrationExecuteUniversityCourseRegistrationService(UniversityCourseRegistrationTask task)
    {
        _task = task;
    }

    public Result<ExecuteUniversityCourseRegistrationResponse> ExecuteUniversityCourseRegistration(ExecuteUniversityCourseRegistrationRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
