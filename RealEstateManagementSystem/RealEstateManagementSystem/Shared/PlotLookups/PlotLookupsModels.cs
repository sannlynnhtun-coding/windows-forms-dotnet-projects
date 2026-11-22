using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Shared.PlotLookups;

#region GetEstateCustomerDetails contracts

public sealed record GetEstateCustomerDetailsRequest(string ConnectionString, string Name);

public sealed record GetEstateCustomerDetailsResponse(DataTable Table);

#endregion

#region GetEstateCustomers contracts

public sealed record GetEstateCustomersRequest(string ConnectionString);

public sealed record GetEstateCustomersResponse(DataTable Table);

#endregion

#region GetPlotChoices contracts

public sealed record GetPlotChoicesRequest(string ConnectionString, int CustomerId);

public sealed record GetPlotChoicesResponse(DataTable Table);

#endregion
