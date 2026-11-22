using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetStockIssueReport;

#region Data contracts

public sealed record GetStockIssueReportRequest(
    string Period,
    string Category,
    string Search,
    DateTime From,
    DateTime To);

public sealed record GetStockIssueReportResponse(DataTable Table, string Template);

#endregion
