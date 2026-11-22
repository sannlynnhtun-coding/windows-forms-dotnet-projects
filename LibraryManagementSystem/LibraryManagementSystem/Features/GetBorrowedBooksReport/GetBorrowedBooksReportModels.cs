using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetBorrowedBooksReport;

#region Data contracts

public sealed record GetBorrowedBooksReportRequest(string Period, DateTime Start, DateTime End);

public sealed record GetBorrowedBooksReportResponse(DataTable Table, string TemplateName);

#endregion
