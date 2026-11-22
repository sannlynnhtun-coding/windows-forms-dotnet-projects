using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Features.Reports.LeaveReports;

#region FindReportEmployees contracts

public sealed record FindReportEmployeesRequest(string Field, string Search);

public sealed record FindReportEmployeesResponse(DataTable Table);

#endregion

#region GetEmployeeLeaveReport contracts

public sealed record GetEmployeeLeaveReportRequest(string Id);

public sealed record GetEmployeeLeaveReportResponse(DataTable Table);

#endregion
