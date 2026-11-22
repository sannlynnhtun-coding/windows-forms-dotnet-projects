using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.IssueStock;

#region Data contracts

public sealed record IssueStockRequest(string Code, string Quantity, DateTime Date, string Unit);

public sealed record IssueStockResponse(string TransactionId);

#endregion
