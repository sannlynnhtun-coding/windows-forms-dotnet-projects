using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Reports.InventoryReports;

#region GetInventoryReport contracts

public sealed record GetInventoryReportRequest(DateTime From, DateTime To);

public sealed record GetInventoryReportResponse(DataTable Table);

#endregion

#region GetItemCatalogReport contracts

public sealed record GetItemCatalogReportRequest();

public sealed record GetItemCatalogReportResponse(DataTable Table);

#endregion

#region GetReturnedStockReport contracts

public sealed record GetReturnedStockReportRequest(string Period);

public sealed record GetReturnedStockReportResponse(DataTable Table);

#endregion

#region GetStockInReport contracts

public sealed record GetStockInReportRequest(string Period);

public sealed record GetStockInReportResponse(DataTable Table);

#endregion

#region GetStockOutReport contracts

public sealed record GetStockOutReportRequest(string Period);

public sealed record GetStockOutReportResponse(DataTable Table);

#endregion
