using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetProductCatalogReport;

#region Data contracts

public sealed record GetProductCatalogReportRequest(
    string Period,
    string Category,
    string Search,
    DateTime From,
    DateTime To);

public sealed record GetProductCatalogReportResponse(DataTable Table, string Template);

#endregion
