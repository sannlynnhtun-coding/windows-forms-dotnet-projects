namespace ClassicSnake.Features.Games.ClassicSnake;

public sealed record ClassicSnakeRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowClassicSnakeRequest;

public sealed record ShowClassicSnakeResponse(
    IReadOnlyList<ClassicSnakeRecordDto> Records);

public sealed record ExecuteClassicSnakeRequest(
    string RecordId,
    int Units);

public sealed record ExecuteClassicSnakeResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
