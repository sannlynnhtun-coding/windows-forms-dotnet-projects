namespace Minesweeper.Features.Games.Minesweeper;

public sealed record MinesweeperRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowMinesweeperRequest;

public sealed record ShowMinesweeperResponse(
    IReadOnlyList<MinesweeperRecordDto> Records);

public sealed record ExecuteMinesweeperRequest(
    string RecordId,
    int Units);

public sealed record ExecuteMinesweeperResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
