using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.Reports.LibraryReports;

#region GetBookCatalogReport contracts

public sealed record GetBookCatalogReportRequest();

public sealed record GetBookCatalogReportResponse(DataTable Table);

#endregion

#region GetBookCopyCountReport contracts

public sealed record GetBookCopyCountReportRequest();

public sealed record GetBookCopyCountReportResponse(DataTable Table);

#endregion

#region GetBorrowedBooksReport contracts

public sealed record GetBorrowedBooksReportRequest(string Period, DateTime Start, DateTime End);

public sealed record GetBorrowedBooksReportResponse(DataTable Table, string TemplateName);

#endregion

#region GetOverdueBooksReport contracts

public sealed record GetOverdueBooksReportRequest(string Period, DateTime Start, DateTime End);

public sealed record GetOverdueBooksReportResponse(DataTable Table, string TemplateName);

#endregion

#region GetReturnedBooksReport contracts

public sealed record GetReturnedBooksReportRequest(string Period, DateTime Start, DateTime End);

public sealed record GetReturnedBooksReportResponse(DataTable Table, string TemplateName);

#endregion
