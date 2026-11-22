using System.Collections.Generic;
using System.Data;
using System;

namespace SchoolLibrarySystem.Features.Reports.ActivityLogs;

#region GetActivityLogsReport contracts

public sealed record GetActivityLogsReportRequest();

public sealed record GetActivityLogsReportResponse(DataTable Table);

#endregion
