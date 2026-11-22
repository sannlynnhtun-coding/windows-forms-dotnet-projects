using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.ReceiveStock;

#region Data contracts

public sealed record ReceiveStockRequest(string Code, string Quantity, DateTime Date);

public sealed record ReceiveStockResponse(string TransactionId);

#endregion
