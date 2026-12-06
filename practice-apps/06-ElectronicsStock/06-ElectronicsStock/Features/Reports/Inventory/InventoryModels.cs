namespace ElectronicsStock.Features.Reports.Inventory;

#region Data contracts

public sealed record ShowReportRequest(DateOnly Date);

public sealed record ShowReportResponse(StoreSnapshot Report);

#endregion
