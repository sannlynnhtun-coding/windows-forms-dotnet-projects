namespace StudentInformationAdmission.Features.Education.StudentInformationAdmission;

public sealed class StudentInformationAdmissionExecuteStudentInformationAdmissionService
{
    private readonly StudentInformationAdmissionTask _task;

    public StudentInformationAdmissionExecuteStudentInformationAdmissionService(StudentInformationAdmissionTask task)
    {
        _task = task;
    }

    public Result<ExecuteStudentInformationAdmissionResponse> ExecuteStudentInformationAdmission(ExecuteStudentInformationAdmissionRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
