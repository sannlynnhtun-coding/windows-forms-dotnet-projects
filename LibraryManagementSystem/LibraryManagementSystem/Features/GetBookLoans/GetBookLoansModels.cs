using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetBookLoans;

#region Data contracts

public sealed record GetBookLoansRequest(string Search);

public sealed record GetBookLoansResponse(DataTable Table);

#endregion
