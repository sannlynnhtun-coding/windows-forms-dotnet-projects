using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetItemCatalogReport;

#region Data contracts

public sealed record GetItemCatalogReportRequest();

public sealed record GetItemCatalogReportResponse(DataTable Table);

#endregion
