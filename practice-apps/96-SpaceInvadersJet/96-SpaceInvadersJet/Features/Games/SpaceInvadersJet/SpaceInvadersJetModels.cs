namespace SpaceInvadersJet.Features.Games.SpaceInvadersJet;

public sealed record SpaceInvadersJetRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowSpaceInvadersJetRequest;

public sealed record ShowSpaceInvadersJetResponse(
    IReadOnlyList<SpaceInvadersJetRecordDto> Records);

public sealed record ExecuteSpaceInvadersJetRequest(
    string RecordId,
    int Units);

public sealed record ExecuteSpaceInvadersJetResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
