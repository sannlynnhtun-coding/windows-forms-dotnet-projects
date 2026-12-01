namespace HangmanWordGuessing.Features.Games.HangmanWordGuessing;

public sealed record HangmanWordGuessingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowHangmanWordGuessingRequest;

public sealed record ShowHangmanWordGuessingResponse(
    IReadOnlyList<HangmanWordGuessingRecordDto> Records);

public sealed record ExecuteHangmanWordGuessingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteHangmanWordGuessingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
