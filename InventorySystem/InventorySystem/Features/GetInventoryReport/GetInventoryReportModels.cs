using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetInventoryReport;

#region Data contracts

public sealed record GetInventoryReportRequest(DateTime From, DateTime To);

public sealed record GetInventoryReportResponse(DataTable Table);

#endregion
