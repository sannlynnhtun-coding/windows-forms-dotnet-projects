using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.BorrowBook;

#region Data contracts

public sealed record BorrowBookRequest(string AccessionNo, string BorrowerId, string Purpose);

public sealed record BorrowBookResponse(DateTime DueDate);

#endregion
