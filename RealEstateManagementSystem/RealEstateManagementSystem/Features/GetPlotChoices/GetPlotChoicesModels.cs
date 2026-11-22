using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotChoices;

#region Data contracts

public sealed record GetPlotChoicesRequest(string ConnectionString, int CustomerId);

public sealed record GetPlotChoicesResponse(DataTable Table);

#endregion
