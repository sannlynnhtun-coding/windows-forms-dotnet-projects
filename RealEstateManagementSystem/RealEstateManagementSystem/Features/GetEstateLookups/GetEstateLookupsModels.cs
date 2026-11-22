using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetEstateLookups;

#region Data contracts

public sealed record GetEstateLookupsRequest(string ConnectionString);

public sealed record GetEstateLookupsResponse(
    DataTable Groups,
    DataTable Companies,
    DataTable Units,
    DataTable Taxes,
    DataTable Items,
    DataTable Accounts);

#endregion
