using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetEmployeeReport;

#region Data contracts

public sealed record GetEmployeeReportRequest(string EmployeeId);

public sealed record GetEmployeeReportResponse(DataTable Table);

#endregion
