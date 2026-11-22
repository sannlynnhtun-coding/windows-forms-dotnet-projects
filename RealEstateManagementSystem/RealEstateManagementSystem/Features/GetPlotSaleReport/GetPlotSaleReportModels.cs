using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotSaleReport;

#region Data contracts

public sealed record GetPlotSaleReportRequest(string ConnectionString, int Id);

public sealed record GetPlotSaleReportResponse(DataSet Data);

#endregion
