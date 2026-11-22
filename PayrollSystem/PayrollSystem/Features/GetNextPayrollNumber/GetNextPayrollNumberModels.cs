using System;
using System.Data;


namespace PayrollSystem.Features.GetNextPayrollNumber;

#region Data contracts

public sealed record GetNextPayrollNumberRequest();

public sealed record GetNextPayrollNumberResponse(string TransactionId);

#endregion
