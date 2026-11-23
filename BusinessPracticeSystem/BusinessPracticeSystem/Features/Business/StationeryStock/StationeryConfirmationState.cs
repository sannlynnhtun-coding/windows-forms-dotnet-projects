namespace BusinessPracticeSystem.Features.Business.StationeryStock;

#region Presentation-owned pending stock confirmation

internal sealed record StationeryConfirmationState(
    SetStationeryReorderLevelRequest? Level = null,
    ReceiveStationeryStockRequest? Receive = null,
    IssueStationeryStockRequest? Issue = null)
{
    internal bool Matches(string scope)
    {
        #region Validate exactly one retained intent without submitting it

        if ((Level is null ? 0 : 1) + (Receive is null ? 0 : 1) + (Issue is null ? 0 : 1) != 1)
            return false;

        return (Level?.ScopeId ?? Receive?.ScopeId ?? Issue?.ScopeId) == scope
            && Guid.TryParse(Level?.OperationId ?? Receive?.OperationId ?? Issue?.OperationId, out _);

        #endregion
    }

    internal string Description => Level is not null ? $"Save reorder level {Level.ReorderLevel:0.###}"
        : Receive is not null ? $"Receive {Receive.Quantity:0.###} | {Receive.Reference}"
        : Issue is not null ? $"Issue {Issue.Quantity:0.###} | {Issue.Reference}" : "Invalid retained request";
}

internal sealed record StationeryConfirmationResult(string ProductId, string Details);

#endregion
