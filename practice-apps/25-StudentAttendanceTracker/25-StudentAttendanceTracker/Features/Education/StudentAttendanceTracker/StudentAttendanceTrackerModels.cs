namespace StudentAttendanceTracker.Features.Education.StudentAttendanceTracker;

public sealed record StudentAttendanceTrackerRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowStudentAttendanceTrackerRequest;

public sealed record ShowStudentAttendanceTrackerResponse(
    IReadOnlyList<StudentAttendanceTrackerRecordDto> Records);

public sealed record ExecuteStudentAttendanceTrackerRequest(
    string RecordId,
    int Units);

public sealed record ExecuteStudentAttendanceTrackerResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
