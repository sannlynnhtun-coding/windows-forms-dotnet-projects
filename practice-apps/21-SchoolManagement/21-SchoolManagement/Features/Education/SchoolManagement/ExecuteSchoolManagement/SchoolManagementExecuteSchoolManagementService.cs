namespace SchoolManagement.Features.Education.SchoolManagement;

public sealed class SchoolManagementExecuteSchoolManagementService
{
    private readonly SchoolManagementTask _task;

    public SchoolManagementExecuteSchoolManagementService(SchoolManagementTask task)
    {
        _task = task;
    }

    public Result<ExecuteSchoolManagementResponse> ExecuteSchoolManagement(ExecuteSchoolManagementRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
