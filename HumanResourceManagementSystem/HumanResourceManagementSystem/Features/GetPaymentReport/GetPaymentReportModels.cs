using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetPaymentReport;

#region Data contracts

public sealed record GetPaymentReportRequest(string EmployeeId, DateTime SalaryDate);

public sealed record GetPaymentReportResponse(DataTable Table);

#endregion
