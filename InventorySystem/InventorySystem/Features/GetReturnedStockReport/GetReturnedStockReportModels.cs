using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetReturnedStockReport;

#region Data contracts

public sealed record GetReturnedStockReportRequest(string Period);

public sealed record GetReturnedStockReportResponse(DataTable Table);

#endregion
