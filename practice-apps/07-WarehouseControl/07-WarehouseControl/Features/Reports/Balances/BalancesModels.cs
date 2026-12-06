namespace WarehouseControl.Features.Reports.Balances;

#region Report contracts

public sealed record ShowBalancesRequest(string Product, string Location);

public sealed record ShowBalancesResponse(
    IReadOnlyList<WarehouseLocation> Locations,
    IReadOnlyList<WarehouseBalance> Balances,
    long Total);

#endregion
