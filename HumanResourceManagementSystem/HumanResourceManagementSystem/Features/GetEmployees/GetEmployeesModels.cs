using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetEmployees;

#region Data contracts

public sealed record GetEmployeesRequest();

public sealed record GetEmployeesResponse(DataTable Table);

#endregion
