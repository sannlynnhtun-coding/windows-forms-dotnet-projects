namespace BrickBreakerArkanoid.Features.Games.BrickBreakerArkanoid;

public sealed record BrickBreakerArkanoidRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowBrickBreakerArkanoidRequest;

public sealed record ShowBrickBreakerArkanoidResponse(
    IReadOnlyList<BrickBreakerArkanoidRecordDto> Records);

public sealed record ExecuteBrickBreakerArkanoidRequest(
    string RecordId,
    int Units);

public sealed record ExecuteBrickBreakerArkanoidResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
