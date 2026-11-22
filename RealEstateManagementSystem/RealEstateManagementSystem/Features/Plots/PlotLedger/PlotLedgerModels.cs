using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Plots.PlotLedger;

#region GetPlotLedger contracts

public sealed record GetPlotLedgerRequest(string ConnectionString, int PlotId);

public sealed record GetPlotLedgerResponse(DataTable Table);

#endregion
