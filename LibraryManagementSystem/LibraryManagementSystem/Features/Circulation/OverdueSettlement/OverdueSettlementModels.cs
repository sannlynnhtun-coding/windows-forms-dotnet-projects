using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

#region CalculateOverdueFee contracts

public sealed record CalculateOverdueFeeRequest(string Hours, string Interval, string Rate, string Tendered);

public sealed record CalculateOverdueFeeResponse(decimal Total, decimal Change);

#endregion

#region GetLoanOverdueDuration contracts

public sealed record GetLoanOverdueDurationRequest(string LoanId);

public sealed record GetLoanOverdueDurationResponse(TimeSpan Duration, int Hours);

#endregion

#region GetOverdueLoans contracts

public sealed record GetOverdueLoansRequest(string Search);

public sealed record GetOverdueLoansResponse(DataTable Table);

#endregion

#region SettleOverdueLoan contracts

public sealed record SettleOverdueLoanRequest(string LoanId, string Interval, string Rate, string Tendered);

public sealed record SettleOverdueLoanResponse(decimal Total, decimal Change);

#endregion
