using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotReceiptReport;

#region Data contracts

public sealed record GetPlotReceiptReportRequest(string ConnectionString, int Id);

public sealed record GetPlotReceiptReportResponse(DataSet Data);

#endregion
