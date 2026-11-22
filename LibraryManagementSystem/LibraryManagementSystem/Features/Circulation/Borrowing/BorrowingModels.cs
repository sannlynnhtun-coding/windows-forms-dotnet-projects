using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.Circulation.Borrowing;

#region BorrowBook contracts

public sealed record BorrowBookRequest(string AccessionNo, string BorrowerId, string Purpose);

public sealed record BorrowBookResponse(DateTime DueDate);

#endregion

#region GetBookLoans contracts

public sealed record GetBookLoansRequest(string Search);

public sealed record GetBookLoansResponse(DataTable Table);

#endregion

#region GetBorrowingOptions contracts

public sealed record GetBorrowingOptionsRequest();

public sealed record GetBorrowingOptionsResponse(DataTable Books, DataTable Borrowers);

#endregion
