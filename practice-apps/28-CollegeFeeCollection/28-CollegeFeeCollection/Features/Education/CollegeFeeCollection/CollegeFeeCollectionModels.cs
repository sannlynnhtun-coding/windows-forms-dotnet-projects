namespace CollegeFeeCollection.Features.Education.CollegeFeeCollection;

public sealed record CollegeFeeCollectionRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowCollegeFeeCollectionRequest;

public sealed record ShowCollegeFeeCollectionResponse(
    IReadOnlyList<CollegeFeeCollectionRecordDto> Records);

public sealed record ExecuteCollegeFeeCollectionRequest(
    string RecordId,
    int Units);

public sealed record ExecuteCollegeFeeCollectionResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
