using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.FindReportEmployees;

#region Data contracts

public sealed record FindReportEmployeesRequest(string Field, string Search);

public sealed record FindReportEmployeesResponse(DataTable Table);

#endregion
