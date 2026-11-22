using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetAvailableStock;

#region Data contracts

public sealed record GetAvailableStockRequest(string Search);

public sealed record GetAvailableStockResponse(DataTable Table);

#endregion
