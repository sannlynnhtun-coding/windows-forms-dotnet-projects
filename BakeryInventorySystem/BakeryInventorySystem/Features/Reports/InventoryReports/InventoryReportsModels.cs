using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Features.Reports.InventoryReports;

#region GetProductCatalogReport contracts

public sealed record GetProductCatalogReportRequest(
    string Period,
    string Category,
    string Search,
    DateTime From,
    DateTime To);

public sealed record GetProductCatalogReportResponse(DataTable Table, string Template);

#endregion

#region GetStockIssueReport contracts

public sealed record GetStockIssueReportRequest(
    string Period,
    string Category,
    string Search,
    DateTime From,
    DateTime To);

public sealed record GetStockIssueReportResponse(DataTable Table, string Template);

#endregion

#region GetStockReceiptReport contracts

public sealed record GetStockReceiptReportRequest(
    string Period,
    string Category,
    string Search,
    DateTime From,
    DateTime To);

public sealed record GetStockReceiptReportResponse(DataTable Table, string Template);

#endregion
