using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetEmployees;

#region Data contracts

public sealed record GetEmployeesRequest(string Search);

public sealed record GetEmployeesResponse(DataTable Table);

#endregion
