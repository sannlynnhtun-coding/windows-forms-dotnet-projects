using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Stock.StockReturnHistory;

#region GetReturnedStockHistory contracts

public sealed record GetReturnedStockHistoryRequest(string Search);

public sealed record GetReturnedStockHistoryResponse(DataTable Table);

#endregion
