using System;
using System.Data;


namespace PayrollSystem.Features.GetEmployees;

#region Data contracts

public sealed record GetEmployeesRequest(string Search);

public sealed record GetEmployeesResponse(DataTable Table);

#endregion
