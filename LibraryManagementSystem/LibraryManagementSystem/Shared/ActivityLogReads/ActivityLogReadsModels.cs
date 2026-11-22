using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Shared.ActivityLogReads;

#region GetActivityLogsReport contracts

public sealed record GetActivityLogsReportRequest();

public sealed record GetActivityLogsReportResponse(DataTable Table);

#endregion
