using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetServiceCallsReport;

#region Data contracts

public sealed record GetServiceCallsReportRequest(string ConnectionString);

public sealed record GetServiceCallsReportResponse(DataTable Table);

#endregion
