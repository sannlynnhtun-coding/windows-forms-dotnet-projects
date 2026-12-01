namespace StudentAttendanceTracker.Features.Education.StudentAttendanceTracker;

public sealed class StudentAttendanceTrackerExecuteStudentAttendanceTrackerService
{
    private readonly StudentAttendanceTrackerTask _task;

    public StudentAttendanceTrackerExecuteStudentAttendanceTrackerService(StudentAttendanceTrackerTask task)
    {
        _task = task;
    }

    public Result<ExecuteStudentAttendanceTrackerResponse> ExecuteStudentAttendanceTracker(ExecuteStudentAttendanceTrackerRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
