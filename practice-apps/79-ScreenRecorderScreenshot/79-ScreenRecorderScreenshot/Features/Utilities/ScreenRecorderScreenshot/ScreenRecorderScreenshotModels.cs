namespace ScreenRecorderScreenshot.Features.Utilities.ScreenRecorderScreenshot;

public sealed record ScreenRecorderScreenshotRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowScreenRecorderScreenshotRequest;

public sealed record ShowScreenRecorderScreenshotResponse(
    IReadOnlyList<ScreenRecorderScreenshotRecordDto> Records);

public sealed record ExecuteScreenRecorderScreenshotRequest(
    string RecordId,
    int Units);

public sealed record ExecuteScreenRecorderScreenshotResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
