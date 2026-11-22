using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetUnpaidPlotInstallments;

#region Data contracts

public sealed record GetUnpaidPlotInstallmentsRequest(string ConnectionString, int PlotId);

public sealed record GetUnpaidPlotInstallmentsResponse(DataTable Table);

#endregion
