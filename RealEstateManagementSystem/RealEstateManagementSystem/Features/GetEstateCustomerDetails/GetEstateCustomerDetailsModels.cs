using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetEstateCustomerDetails;

#region Data contracts

public sealed record GetEstateCustomerDetailsRequest(string ConnectionString, string Name);

public sealed record GetEstateCustomerDetailsResponse(DataTable Table);

#endregion
