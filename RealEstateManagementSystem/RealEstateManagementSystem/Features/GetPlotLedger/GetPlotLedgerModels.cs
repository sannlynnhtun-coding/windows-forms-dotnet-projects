using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotLedger;

#region Data contracts

public sealed record GetPlotLedgerRequest(string ConnectionString, int PlotId);

public sealed record GetPlotLedgerResponse(DataTable Table);

#endregion
