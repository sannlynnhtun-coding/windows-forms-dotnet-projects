using BusinessPracticeSystem.Shared.Stock;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

#region Presentation-owned confirmation envelope

internal sealed record BookstoreConfirmationState(
    SaveBookstoreBookRequest? Save = null,
    ReceiveBookstoreStockRequest? Receive = null,
    CompleteBookstoreSaleRequest? Sale = null)
{
    internal bool Matches(string scope)
    {
        #region Validate one explicitly typed retained action without submitting it

        if ((Save is null ? 0 : 1) + (Receive is null ? 0 : 1) + (Sale is null ? 0 : 1) != 1)
            return false;

        var selectedScope = Save?.ScopeId ?? Receive?.ScopeId ?? Sale?.ScopeId;
        var operation = Save?.OperationId ?? Receive?.OperationId ?? Sale?.OperationId;

        return selectedScope == scope && Guid.TryParse(operation, out _)
            && (Sale is null || Sale.Lines is not null);

        #endregion
    }

    internal string Description => Save is not null ? "Save book: " + Save.Title
        : Receive is not null ? $"Receive {Receive.Quantity:0} book copies"
        : Sale is not null ? $"Book sale: {Sale.Lines.Count} lines, tender USD {Sale.Tender:0.00}, date {Sale.BusinessDate:yyyy-MM-dd}"
        : "Invalid confirmation";
}

internal sealed record BookstoreActionOutcome(string ProductId, SaleReceipt? Receipt = null);

#endregion
