using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Shared.AccountLookups;

#region GetEstateAccountDetails contracts

public sealed record GetEstateAccountDetailsRequest(string ConnectionString, string Name);

public sealed record GetEstateAccountDetailsResponse(DataTable Table);

#endregion
