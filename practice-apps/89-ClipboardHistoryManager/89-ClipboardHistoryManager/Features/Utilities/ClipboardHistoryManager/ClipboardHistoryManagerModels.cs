namespace ClipboardHistoryManager.Features.Utilities.ClipboardHistoryManager;

public sealed record ClipboardHistoryManagerRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowClipboardHistoryManagerRequest;

public sealed record ShowClipboardHistoryManagerResponse(
    IReadOnlyList<ClipboardHistoryManagerRecordDto> Records);

public sealed record ExecuteClipboardHistoryManagerRequest(
    string RecordId,
    int Units);

public sealed record ExecuteClipboardHistoryManagerResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
