using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetEstateAccountDetails;

#region Data contracts

public sealed record GetEstateAccountDetailsRequest(string ConnectionString, string Name);

public sealed record GetEstateAccountDetailsResponse(DataTable Table);

#endregion
