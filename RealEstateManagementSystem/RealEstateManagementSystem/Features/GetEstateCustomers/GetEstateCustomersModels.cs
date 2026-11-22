using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetEstateCustomers;

#region Data contracts

public sealed record GetEstateCustomersRequest(string ConnectionString);

public sealed record GetEstateCustomersResponse(DataTable Table);

#endregion
