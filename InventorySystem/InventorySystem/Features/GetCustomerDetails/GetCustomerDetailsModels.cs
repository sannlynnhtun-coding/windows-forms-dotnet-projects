using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetCustomerDetails;

#region Data contracts

public sealed record GetCustomerDetailsRequest(string Id);

public sealed record GetCustomerDetailsResponse(DataTable Table);

#endregion
