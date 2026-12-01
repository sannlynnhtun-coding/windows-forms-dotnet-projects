namespace MemoryCardMatching.Features.Games.MemoryCardMatching;

public sealed record MemoryCardMatchingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowMemoryCardMatchingRequest;

public sealed record ShowMemoryCardMatchingResponse(
    IReadOnlyList<MemoryCardMatchingRecordDto> Records);

public sealed record ExecuteMemoryCardMatchingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteMemoryCardMatchingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
