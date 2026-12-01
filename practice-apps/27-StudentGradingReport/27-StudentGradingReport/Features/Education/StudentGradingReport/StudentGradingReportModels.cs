namespace StudentGradingReport.Features.Education.StudentGradingReport;

public sealed record StudentGradingReportRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowStudentGradingReportRequest;

public sealed record ShowStudentGradingReportResponse(
    IReadOnlyList<StudentGradingReportRecordDto> Records);

public sealed record ExecuteStudentGradingReportRequest(
    string RecordId,
    int Units);

public sealed record ExecuteStudentGradingReportResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
