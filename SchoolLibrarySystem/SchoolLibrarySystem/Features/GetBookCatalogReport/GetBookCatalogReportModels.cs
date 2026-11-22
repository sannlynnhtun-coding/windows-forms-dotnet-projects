using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.GetBookCatalogReport;

#region Data contracts

public sealed record GetBookCatalogReportRequest();

public sealed record GetBookCatalogReportResponse(DataTable Table);

#endregion
