using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.CancelStockIssue;

#region Data contracts

public sealed record CancelStockIssueRequest(string TransactionId);

public sealed record CancelStockIssueResponse();

#endregion
