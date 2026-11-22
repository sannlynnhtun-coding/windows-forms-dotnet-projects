using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetLoanDetails;

#region Data contracts

public sealed record GetLoanDetailsRequest(string LoanId);

public sealed record GetLoanDetailsResponse(DataTable Table);

#endregion
