using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.GetBorrowers;

#region Data contracts

public sealed record GetBorrowersRequest();

public sealed record GetBorrowersResponse(DataTable Table);

#endregion
