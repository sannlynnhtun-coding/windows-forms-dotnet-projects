using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetSelectedEmployeeReport;

#region Data contracts

public sealed record GetSelectedEmployeeReportRequest(string Id);

public sealed record GetSelectedEmployeeReportResponse(DataTable Table);

#endregion
