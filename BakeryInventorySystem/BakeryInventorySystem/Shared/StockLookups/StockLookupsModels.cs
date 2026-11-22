using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Shared.StockLookups;

#region GetNextStockNumber contracts

public sealed record GetNextStockNumberRequest();

public sealed record GetNextStockNumberResponse(string Id);

#endregion
