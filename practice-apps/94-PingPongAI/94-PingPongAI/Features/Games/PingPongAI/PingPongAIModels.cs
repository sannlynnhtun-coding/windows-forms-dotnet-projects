namespace PingPongAI.Features.Games.PingPongAI;

public sealed record PingPongAIRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowPingPongAIRequest;

public sealed record ShowPingPongAIResponse(
    IReadOnlyList<PingPongAIRecordDto> Records);

public sealed record ExecutePingPongAIRequest(
    string RecordId,
    int Units);

public sealed record ExecutePingPongAIResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
