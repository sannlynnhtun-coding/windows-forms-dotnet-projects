namespace WholesaleDistribution.Features.Business.WholesaleDistribution;

public sealed record WholesaleDistributionItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowWholesaleDistributionRequest;

public sealed record ShowWholesaleDistributionResponse(
    IReadOnlyList<WholesaleDistributionItemDto> Items);

public sealed record ExecuteWholesaleDistributionRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteWholesaleDistributionResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
