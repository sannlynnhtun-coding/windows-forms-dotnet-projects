using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetCompanies;

#region Data contracts

public sealed record GetCompaniesRequest();

public sealed record GetCompaniesResponse(DataTable Table);

#endregion
