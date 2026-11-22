using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.ReturnStock;

#region Data contracts

public sealed record ReturnStockLine(string StockOutId, int Quantity);

public sealed record ReturnStockRequest(
    string TransactionId,
    System.Collections.Generic.IReadOnlyList<ReturnStockLine> Lines);

public sealed record ReturnStockResponse(string ReturnId);

#endregion
