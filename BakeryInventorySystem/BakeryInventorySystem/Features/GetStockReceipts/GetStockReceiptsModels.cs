using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetStockReceipts;

#region Data contracts

public sealed record GetStockReceiptsRequest(string Search);

public sealed record GetStockReceiptsResponse(DataTable Table);

#endregion
