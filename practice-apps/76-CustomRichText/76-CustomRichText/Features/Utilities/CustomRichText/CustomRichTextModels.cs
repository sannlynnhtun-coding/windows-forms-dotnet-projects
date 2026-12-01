namespace CustomRichText.Features.Utilities.CustomRichText;

public sealed record CustomRichTextRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowCustomRichTextRequest;

public sealed record ShowCustomRichTextResponse(
    IReadOnlyList<CustomRichTextRecordDto> Records);

public sealed record ExecuteCustomRichTextRequest(
    string RecordId,
    int Units);

public sealed record ExecuteCustomRichTextResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
