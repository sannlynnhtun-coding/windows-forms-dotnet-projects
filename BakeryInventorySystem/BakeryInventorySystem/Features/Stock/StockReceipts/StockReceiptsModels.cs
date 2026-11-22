using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Features.Stock.StockReceipts;

#region CancelStockReceipt contracts

public sealed record CancelStockReceiptRequest(string TransactionId);

public sealed record CancelStockReceiptResponse();

#endregion

#region GetStockReceipts contracts

public sealed record GetStockReceiptsRequest(string Search);

public sealed record GetStockReceiptsResponse(DataTable Table);

#endregion

#region ReceiveStock contracts

public sealed record ReceiveStockRequest(string Code, string Quantity, DateTime Date);

public sealed record ReceiveStockResponse(string TransactionId);

#endregion
