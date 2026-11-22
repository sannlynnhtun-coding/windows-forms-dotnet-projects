using System;
using System.Data;


namespace PayrollSystem.Features.DeleteEmployee;

#region Data contracts

public sealed record DeleteEmployeeRequest(string Code);

public sealed record DeleteEmployeeResponse(string Code);

#endregion
