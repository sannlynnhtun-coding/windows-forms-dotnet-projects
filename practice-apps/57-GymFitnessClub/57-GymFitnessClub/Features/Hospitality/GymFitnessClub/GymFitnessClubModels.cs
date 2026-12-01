namespace GymFitnessClub.Features.Hospitality.GymFitnessClub;

public sealed record GymFitnessClubRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowGymFitnessClubRequest;

public sealed record ShowGymFitnessClubResponse(
    IReadOnlyList<GymFitnessClubRecordDto> Records);

public sealed record ExecuteGymFitnessClubRequest(
    string RecordId,
    int Units);

public sealed record ExecuteGymFitnessClubResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
