using CafeBilling.Shared.Reporting;

namespace CafeBilling.Features.Home.Overview;

#region Data contracts

public sealed record OverviewResponse(
    string Day,
    long TotalMinor,
    IReadOnlyList<OverviewReceipt> Receipts,
    IReadOnlyList<OverviewProduct> Popular);

#endregion
