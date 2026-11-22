using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetReturnTransactions;

#region Data contracts

public sealed record GetReturnTransactionsRequest();

public sealed record GetReturnTransactionsResponse(DataTable Table);

#endregion
