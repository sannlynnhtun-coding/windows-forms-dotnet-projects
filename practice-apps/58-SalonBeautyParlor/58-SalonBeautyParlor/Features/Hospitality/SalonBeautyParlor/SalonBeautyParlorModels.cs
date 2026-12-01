namespace SalonBeautyParlor.Features.Hospitality.SalonBeautyParlor;

public sealed record SalonBeautyParlorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowSalonBeautyParlorRequest;

public sealed record ShowSalonBeautyParlorResponse(
    IReadOnlyList<SalonBeautyParlorRecordDto> Records);

public sealed record ExecuteSalonBeautyParlorRequest(
    string RecordId,
    int Units);

public sealed record ExecuteSalonBeautyParlorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
