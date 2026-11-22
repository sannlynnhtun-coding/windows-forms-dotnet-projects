using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotInstallments;

#region Data contracts

public sealed record GetPlotInstallmentsRequest(string ConnectionString, int PlotId);

public sealed record GetPlotInstallmentsResponse(DataTable Table);

#endregion
