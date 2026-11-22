using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.IssueStock;

#region Data contracts

public sealed record IssueStockLine(string ItemId, int Quantity);

public sealed record IssueStockRequest(
    string CustomerId,
    System.Collections.Generic.IReadOnlyList<IssueStockLine> Lines);

public sealed record IssueStockResponse(string TransactionId);

#endregion
