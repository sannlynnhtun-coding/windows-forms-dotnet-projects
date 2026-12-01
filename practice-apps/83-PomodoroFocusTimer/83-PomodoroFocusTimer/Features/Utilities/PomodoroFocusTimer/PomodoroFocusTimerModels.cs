namespace PomodoroFocusTimer.Features.Utilities.PomodoroFocusTimer;

public sealed record PomodoroFocusTimerRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowPomodoroFocusTimerRequest;

public sealed record ShowPomodoroFocusTimerResponse(
    IReadOnlyList<PomodoroFocusTimerRecordDto> Records);

public sealed record ExecutePomodoroFocusTimerRequest(
    string RecordId,
    int Units);

public sealed record ExecutePomodoroFocusTimerResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
