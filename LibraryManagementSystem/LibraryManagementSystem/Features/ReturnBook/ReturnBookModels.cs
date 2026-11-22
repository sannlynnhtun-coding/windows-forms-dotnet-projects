using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.ReturnBook;

#region Data contracts

public sealed record ReturnBookRequest(string LoanId);

public sealed record ReturnBookResponse(string AccessionNo);

#endregion
