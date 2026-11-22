using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetReturnedBooksReport;

#region Data contracts

public sealed record GetReturnedBooksReportRequest(string Period, DateTime Start, DateTime End);

public sealed record GetReturnedBooksReportResponse(DataTable Table, string TemplateName);

#endregion
