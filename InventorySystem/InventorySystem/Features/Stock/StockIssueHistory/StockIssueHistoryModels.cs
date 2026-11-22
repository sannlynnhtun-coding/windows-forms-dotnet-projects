using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Stock.StockIssueHistory;

#region GetStockOutHistory contracts

public sealed record GetStockOutHistoryRequest(string Search);

public sealed record GetStockOutHistoryResponse(DataTable Table);

#endregion
