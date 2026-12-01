namespace BasicImageEditor.Features.Utilities.BasicImageEditor;

public sealed record BasicImageEditorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowBasicImageEditorRequest;

public sealed record ShowBasicImageEditorResponse(
    IReadOnlyList<BasicImageEditorRecordDto> Records);

public sealed record ExecuteBasicImageEditorRequest(
    string RecordId,
    int Units);

public sealed record ExecuteBasicImageEditorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
