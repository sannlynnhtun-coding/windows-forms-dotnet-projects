using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetStockInReport;

#region Data contracts

public sealed record GetStockInReportRequest(string Period);

public sealed record GetStockInReportResponse(DataTable Table);

#endregion
