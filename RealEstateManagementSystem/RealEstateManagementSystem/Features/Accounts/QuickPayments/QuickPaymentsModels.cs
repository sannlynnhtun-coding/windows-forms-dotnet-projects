using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Accounts.QuickPayments;

#region GetNextQuickPaymentNumber contracts

public sealed record GetNextQuickPaymentNumberRequest(string ConnectionString);

public sealed record GetNextQuickPaymentNumberResponse(int Id);

#endregion

#region RecordQuickPayment contracts

public sealed record RecordQuickPaymentRequest(
    string ConnectionString,
    string AccountName,
    string Amount,
    DateTime Date,
    string PaymentMode,
    string ChequeNumber,
    DateTime ChequeDate);

public sealed record RecordQuickPaymentResponse(int VoucherNumber, int PostingId);

#endregion
