using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Reports.ServiceCallReports;

#region GetServiceCallsReport contracts

public sealed record GetServiceCallsReportRequest(string ConnectionString);

public sealed record GetServiceCallsReportResponse(DataTable Table);

#endregion
