namespace MP3MediaPlayer.Features.Utilities.MP3MediaPlayer;

public sealed record MP3MediaPlayerRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowMP3MediaPlayerRequest;

public sealed record ShowMP3MediaPlayerResponse(
    IReadOnlyList<MP3MediaPlayerRecordDto> Records);

public sealed record ExecuteMP3MediaPlayerRequest(
    string RecordId,
    int Units);

public sealed record ExecuteMP3MediaPlayerResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
