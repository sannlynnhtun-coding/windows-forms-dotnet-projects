using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetBookCopyCountReport;

#region Data contracts

public sealed record GetBookCopyCountReportRequest();

public sealed record GetBookCopyCountReportResponse(DataTable Table);

#endregion
