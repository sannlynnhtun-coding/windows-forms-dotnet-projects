namespace TeacherTimetableClass.Features.Education.TeacherTimetableClass;

public sealed class TeacherTimetableClassExecuteTeacherTimetableClassService
{
    private readonly TeacherTimetableClassTask _task;

    public TeacherTimetableClassExecuteTeacherTimetableClassService(TeacherTimetableClassTask task)
    {
        _task = task;
    }

    public Result<ExecuteTeacherTimetableClassResponse> ExecuteTeacherTimetableClass(ExecuteTeacherTimetableClassRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
