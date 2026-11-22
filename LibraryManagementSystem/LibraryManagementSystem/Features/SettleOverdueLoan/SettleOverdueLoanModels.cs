using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.SettleOverdueLoan;

#region Data contracts

public sealed record SettleOverdueLoanRequest(string LoanId, string Interval, string Rate, string Tendered);

public sealed record SettleOverdueLoanResponse(decimal Total, decimal Change);

#endregion
