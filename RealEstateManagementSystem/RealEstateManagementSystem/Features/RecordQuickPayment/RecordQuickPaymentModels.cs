using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.RecordQuickPayment;

#region Data contracts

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
