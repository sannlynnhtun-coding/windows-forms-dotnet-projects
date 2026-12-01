namespace HRLeaveShift.Features.Enterprise.HRLeaveShift;

public sealed record HRLeaveShiftRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowHRLeaveShiftRequest;

public sealed record ShowHRLeaveShiftResponse(
    IReadOnlyList<HRLeaveShiftRecordDto> Records);

public sealed record ExecuteHRLeaveShiftRequest(
    string RecordId,
    int Units);

public sealed record ExecuteHRLeaveShiftResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
