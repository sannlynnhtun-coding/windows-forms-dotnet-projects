using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Stock.StockIssues;

#region GetAvailableStock contracts

public sealed record GetAvailableStockRequest(string Search);

public sealed record GetAvailableStockResponse(DataTable Table);

#endregion

#region GetCustomerDetails contracts

public sealed record GetCustomerDetailsRequest(string Id);

public sealed record GetCustomerDetailsResponse(DataTable Table);

#endregion

#region GetCustomers contracts

public sealed record GetCustomersRequest();

public sealed record GetCustomersResponse(DataTable Table);

#endregion

#region IssueStock contracts

public sealed record IssueStockLine(string ItemId, int Quantity);

public sealed record IssueStockRequest(
    string CustomerId,
    System.Collections.Generic.IReadOnlyList<IssueStockLine> Lines);

public sealed record IssueStockResponse(string TransactionId);

#endregion
