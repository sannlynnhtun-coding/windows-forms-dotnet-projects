using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetStockOutReport;

#region Data contracts

public sealed record GetStockOutReportRequest(string Period);

public sealed record GetStockOutReportResponse(DataTable Table);

#endregion
