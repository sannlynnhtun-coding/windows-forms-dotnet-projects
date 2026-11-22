using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.Circulation.Returns;

#region GetLoanDetails contracts

public sealed record GetLoanDetailsRequest(string LoanId);

public sealed record GetLoanDetailsResponse(DataTable Table);

#endregion

#region GetReturnableLoans contracts

public sealed record GetReturnableLoansRequest(string Search);

public sealed record GetReturnableLoansResponse(DataTable Table);

#endregion

#region GetReturnedBooks contracts

public sealed record GetReturnedBooksRequest(string Search);

public sealed record GetReturnedBooksResponse(DataTable Table);

#endregion

#region ReturnBook contracts

public sealed record ReturnBookRequest(string LoanId);

public sealed record ReturnBookResponse(string AccessionNo);

#endregion
