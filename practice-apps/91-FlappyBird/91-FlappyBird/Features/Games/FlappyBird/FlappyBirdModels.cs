namespace FlappyBird.Features.Games.FlappyBird;

public sealed record FlappyBirdRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowFlappyBirdRequest;

public sealed record ShowFlappyBirdResponse(
    IReadOnlyList<FlappyBirdRecordDto> Records);

public sealed record ExecuteFlappyBirdRequest(
    string RecordId,
    int Units);

public sealed record ExecuteFlappyBirdResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
