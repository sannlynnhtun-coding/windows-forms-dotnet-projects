using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetCustomers;

#region Data contracts

public sealed record GetCustomersRequest();

public sealed record GetCustomersResponse(DataTable Table);

#endregion
