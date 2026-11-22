using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.GetActivityLogsReport;

#region Data contracts

public sealed record GetActivityLogsReportRequest();

public sealed record GetActivityLogsReportResponse(DataTable Table);

#endregion
