using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.GetOverdueLoans;

#region Data contracts

public sealed record GetOverdueLoansRequest(string Search);

public sealed record GetOverdueLoansResponse(DataTable Table);

#endregion
