namespace TeacherTimetableClass.Features.Education.TeacherTimetableClass;

public sealed record TeacherTimetableClassRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowTeacherTimetableClassRequest;

public sealed record ShowTeacherTimetableClassResponse(
    IReadOnlyList<TeacherTimetableClassRecordDto> Records);

public sealed record ExecuteTeacherTimetableClassRequest(
    string RecordId,
    int Units);

public sealed record ExecuteTeacherTimetableClassResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
