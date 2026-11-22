using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.Reports.EmployeeReports;

#region GetEmployeeReport contracts

public sealed record GetEmployeeReportRequest(string EmployeeId);

public sealed record GetEmployeeReportResponse(DataTable Table);

#endregion
