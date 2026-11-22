using System;
using System.Data;


namespace PayrollSystem.Features.GetWeeklyPayrollReport;

#region Data contracts

public sealed record GetWeeklyPayrollReportRequest();

public sealed record GetWeeklyPayrollReportResponse(DataTable Table);

#endregion
