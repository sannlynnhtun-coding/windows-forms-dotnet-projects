using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetStockReceiptReport;

#region Data contracts

public sealed record GetStockReceiptReportRequest(
    string Period,
    string Category,
    string Search,
    DateTime From,
    DateTime To);

public sealed record GetStockReceiptReportResponse(DataTable Table, string Template);

#endregion
