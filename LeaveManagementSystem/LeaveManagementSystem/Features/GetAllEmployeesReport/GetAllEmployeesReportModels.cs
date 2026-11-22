using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetAllEmployeesReport;

#region Data contracts

public sealed record GetAllEmployeesReportRequest();

public sealed record GetAllEmployeesReportResponse(DataTable Table);

#endregion
