using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetReturnCustomer;

#region Data contracts

public sealed record GetReturnCustomerRequest(string TransactionId);

public sealed record GetReturnCustomerResponse(DataTable Table);

#endregion
