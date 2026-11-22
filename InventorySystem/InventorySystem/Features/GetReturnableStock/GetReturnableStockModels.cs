using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetReturnableStock;

#region Data contracts

public sealed record GetReturnableStockRequest(string TransactionId);

public sealed record GetReturnableStockResponse(DataTable Table);

#endregion
