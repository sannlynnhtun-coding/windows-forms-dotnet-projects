namespace MultiBranchSync.Features.Business.MultiBranchSync;

public sealed record MultiBranchSyncItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowMultiBranchSyncRequest;

public sealed record ShowMultiBranchSyncResponse(
    IReadOnlyList<MultiBranchSyncItemDto> Items);

public sealed record ExecuteMultiBranchSyncRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteMultiBranchSyncResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
