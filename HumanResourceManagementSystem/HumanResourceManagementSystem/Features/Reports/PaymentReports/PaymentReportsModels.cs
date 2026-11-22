using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.Reports.PaymentReports;

#region GetPaymentReport contracts

public sealed record GetPaymentReportRequest(string EmployeeId, DateTime SalaryDate);

public sealed record GetPaymentReportResponse(DataTable Table);

#endregion
