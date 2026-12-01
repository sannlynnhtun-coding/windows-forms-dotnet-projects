namespace UniversityDormitoryHostel.Features.Education.UniversityDormitoryHostel;

public sealed class UniversityDormitoryHostelExecuteUniversityDormitoryHostelService
{
    private readonly UniversityDormitoryHostelTask _task;

    public UniversityDormitoryHostelExecuteUniversityDormitoryHostelService(UniversityDormitoryHostelTask task)
    {
        _task = task;
    }

    public Result<ExecuteUniversityDormitoryHostelResponse> ExecuteUniversityDormitoryHostel(ExecuteUniversityDormitoryHostelRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
