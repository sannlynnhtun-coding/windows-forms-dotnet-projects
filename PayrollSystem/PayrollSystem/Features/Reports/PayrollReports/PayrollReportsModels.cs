using System.Data;
using System;

namespace PayrollSystem.Features.Reports.PayrollReports;

#region GetPayslipReport contracts

public sealed record GetPayslipReportRequest();

public sealed record GetPayslipReportResponse(DataTable Table);

#endregion

#region GetWeeklyPayrollReport contracts

public sealed record GetWeeklyPayrollReportRequest();

public sealed record GetWeeklyPayrollReportResponse(DataTable Table);

#endregion
