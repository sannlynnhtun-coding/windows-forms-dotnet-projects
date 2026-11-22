using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Features.Stock.StockIssues;

#region CancelStockIssue contracts

public sealed record CancelStockIssueRequest(string TransactionId);

public sealed record CancelStockIssueResponse();

#endregion

#region GetStockIssues contracts

public sealed record GetStockIssuesRequest(string Search);

public sealed record GetStockIssuesResponse(DataTable Table);

#endregion

#region IssueStock contracts

public sealed record IssueStockRequest(string Code, string Quantity, DateTime Date, string Unit);

public sealed record IssueStockResponse(string TransactionId);

#endregion
