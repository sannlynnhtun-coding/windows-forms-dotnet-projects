namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

#region Immutable party contracts

public sealed record PartyChoice(string PartyId, string Type, string Reference, string Name, long Revision);

public sealed record SavePracticePartyRequest(
    string ScopeId,
    string OperationId,
    string? PartyId,
    long ExpectedRevision,
    string Type,
    string Reference,
    string Name);

public sealed record SavePracticePartyResponse(string PartyId, long Revision);

public sealed record GetPracticePartiesRequest(string ScopeId, string Type);

public sealed record GetPracticePartiesResponse(IReadOnlyList<PartyChoice> Parties);

#endregion
