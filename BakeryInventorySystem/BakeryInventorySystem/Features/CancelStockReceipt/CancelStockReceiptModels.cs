using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.CancelStockReceipt;

#region Data contracts

public sealed record CancelStockReceiptRequest(string TransactionId);

public sealed record CancelStockReceiptResponse();

#endregion
