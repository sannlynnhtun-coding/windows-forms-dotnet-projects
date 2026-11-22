using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetEnrollmentChartReport;

#region Data contracts

public sealed record GetEnrollmentChartReportRequest();

public sealed record GetEnrollmentChartReportResponse(DataTable Table);

#endregion
