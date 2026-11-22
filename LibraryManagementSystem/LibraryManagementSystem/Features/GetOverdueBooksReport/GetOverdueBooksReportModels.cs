using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetOverdueBooksReport;

#region Data contracts

public sealed record GetOverdueBooksReportRequest(string Period, DateTime Start, DateTime End);

public sealed record GetOverdueBooksReportResponse(DataTable Table, string TemplateName);

#endregion
