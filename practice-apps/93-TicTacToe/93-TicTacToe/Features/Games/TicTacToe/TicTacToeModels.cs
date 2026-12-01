namespace TicTacToe.Features.Games.TicTacToe;

public sealed record TicTacToeRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowTicTacToeRequest;

public sealed record ShowTicTacToeResponse(
    IReadOnlyList<TicTacToeRecordDto> Records);

public sealed record ExecuteTicTacToeRequest(
    string RecordId,
    int Units);

public sealed record ExecuteTicTacToeResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
