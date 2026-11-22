using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetBorrowingOptions;

#region Data contracts

public sealed record GetBorrowingOptionsRequest();

public sealed record GetBorrowingOptionsResponse(DataTable Books, DataTable Borrowers);

#endregion
