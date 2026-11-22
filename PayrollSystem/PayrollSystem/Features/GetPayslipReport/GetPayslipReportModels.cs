using System;
using System.Data;


namespace PayrollSystem.Features.GetPayslipReport;

#region Data contracts

public sealed record GetPayslipReportRequest();

public sealed record GetPayslipReportResponse(DataTable Table);

#endregion
