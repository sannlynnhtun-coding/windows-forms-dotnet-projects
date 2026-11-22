using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetStockOutHistory;

#region Data contracts

public sealed record GetStockOutHistoryRequest(string Search);

public sealed record GetStockOutHistoryResponse(DataTable Table);

#endregion
