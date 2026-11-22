using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetEmployeeLeaveReport;

#region Data contracts

public sealed record GetEmployeeLeaveReportRequest(string Id);

public sealed record GetEmployeeLeaveReportResponse(DataTable Table);

#endregion
