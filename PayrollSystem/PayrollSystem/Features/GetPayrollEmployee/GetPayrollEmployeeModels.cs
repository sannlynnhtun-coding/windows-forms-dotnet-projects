using System;
using System.Data;


namespace PayrollSystem.Features.GetPayrollEmployee;

#region Data contracts

public sealed record GetPayrollEmployeeRequest(string Code);

public sealed record GetPayrollEmployeeResponse(DataTable Table);

#endregion
