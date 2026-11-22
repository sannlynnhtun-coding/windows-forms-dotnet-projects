using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetStockIssues;

#region Data contracts

public sealed record GetStockIssuesRequest(string Search);

public sealed record GetStockIssuesResponse(DataTable Table);

#endregion
