using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Stock.StockReturns;

#region GetReturnableStock contracts

public sealed record GetReturnableStockRequest(string TransactionId);

public sealed record GetReturnableStockResponse(DataTable Table);

#endregion

#region GetReturnCustomer contracts

public sealed record GetReturnCustomerRequest(string TransactionId);

public sealed record GetReturnCustomerResponse(DataTable Table);

#endregion

#region GetReturnTransactions contracts

public sealed record GetReturnTransactionsRequest();

public sealed record GetReturnTransactionsResponse(DataTable Table);

#endregion

#region ReturnStock contracts

public sealed record ReturnStockLine(string StockOutId, int Quantity);

public sealed record ReturnStockRequest(
    string TransactionId,
    System.Collections.Generic.IReadOnlyList<ReturnStockLine> Lines);

public sealed record ReturnStockResponse(string ReturnId);

#endregion
