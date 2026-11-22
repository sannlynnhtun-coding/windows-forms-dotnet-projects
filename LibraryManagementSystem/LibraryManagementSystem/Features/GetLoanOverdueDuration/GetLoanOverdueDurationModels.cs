using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetLoanOverdueDuration;

#region Data contracts

public sealed record GetLoanOverdueDurationRequest(string LoanId);

public sealed record GetLoanOverdueDurationResponse(TimeSpan Duration, int Hours);

#endregion
