using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotSales;

#region Data contracts

public sealed record GetPlotSalesRequest(string ConnectionString, bool UseDateRange, DateTime From, DateTime To);

public sealed record GetPlotSalesResponse(DataTable Table);

#endregion
