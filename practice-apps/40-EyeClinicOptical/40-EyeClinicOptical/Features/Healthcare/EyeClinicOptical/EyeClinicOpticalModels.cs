namespace EyeClinicOptical.Features.Healthcare.EyeClinicOptical;

public sealed record EyeClinicOpticalRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowEyeClinicOpticalRequest;

public sealed record ShowEyeClinicOpticalResponse(
    IReadOnlyList<EyeClinicOpticalRecordDto> Records);

public sealed record ExecuteEyeClinicOpticalRequest(
    string RecordId,
    int Units);

public sealed record ExecuteEyeClinicOpticalResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
