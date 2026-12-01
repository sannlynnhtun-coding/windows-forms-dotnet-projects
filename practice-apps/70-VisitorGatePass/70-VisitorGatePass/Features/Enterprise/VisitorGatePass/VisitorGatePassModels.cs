namespace VisitorGatePass.Features.Enterprise.VisitorGatePass;

public sealed record VisitorGatePassRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowVisitorGatePassRequest;

public sealed record ShowVisitorGatePassResponse(
    IReadOnlyList<VisitorGatePassRecordDto> Records);

public sealed record ExecuteVisitorGatePassRequest(
    string RecordId,
    int Units);

public sealed record ExecuteVisitorGatePassResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
