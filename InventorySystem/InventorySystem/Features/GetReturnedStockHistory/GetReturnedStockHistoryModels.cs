using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetReturnedStockHistory;

#region Data contracts

public sealed record GetReturnedStockHistoryRequest(string Search);

public sealed record GetReturnedStockHistoryResponse(DataTable Table);

#endregion
