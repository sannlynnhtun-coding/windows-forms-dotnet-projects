namespace StudentGradingReport.Features.Education.StudentGradingReport;

public sealed class StudentGradingReportExecuteStudentGradingReportService
{
    private readonly StudentGradingReportTask _task;

    public StudentGradingReportExecuteStudentGradingReportService(StudentGradingReportTask task)
    {
        _task = task;
    }

    public Result<ExecuteStudentGradingReportResponse> ExecuteStudentGradingReport(ExecuteStudentGradingReportRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
