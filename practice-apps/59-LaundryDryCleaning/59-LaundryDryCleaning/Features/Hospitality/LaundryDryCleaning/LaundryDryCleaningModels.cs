namespace LaundryDryCleaning.Features.Hospitality.LaundryDryCleaning;

public sealed record LaundryDryCleaningRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowLaundryDryCleaningRequest;

public sealed record ShowLaundryDryCleaningResponse(
    IReadOnlyList<LaundryDryCleaningRecordDto> Records);

public sealed record ExecuteLaundryDryCleaningRequest(
    string RecordId,
    int Units);

public sealed record ExecuteLaundryDryCleaningResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
