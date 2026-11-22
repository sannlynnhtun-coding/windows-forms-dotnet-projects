using System;
using System.Data;


namespace PayrollSystem.Features.GetPayrollHistory;

#region Data contracts

public sealed record GetPayrollHistoryRequest(string Search);

public sealed record GetPayrollHistoryResponse(DataTable Table);

#endregion
