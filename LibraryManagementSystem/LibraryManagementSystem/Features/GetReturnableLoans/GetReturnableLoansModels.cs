using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetReturnableLoans;

#region Data contracts

public sealed record GetReturnableLoansRequest(string Search);

public sealed record GetReturnableLoansResponse(DataTable Table);

#endregion
