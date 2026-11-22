using System;
using System.Data;


namespace PayrollSystem.Features.GetEmployeeDetails;

#region Data contracts

public sealed record GetEmployeeDetailsRequest(string Code);

public sealed record GetEmployeeDetailsResponse(DataTable Table);

#endregion
