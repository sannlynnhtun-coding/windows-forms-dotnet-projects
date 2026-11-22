using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.RecordQuickReceipt;

#region Data contracts

public sealed record RecordQuickReceiptRequest(
    string ConnectionString,
    string AccountName,
    string Amount,
    DateTime Date,
    string PaymentMode,
    string ChequeNumber,
    DateTime ChequeDate);

public sealed record RecordQuickReceiptResponse(int VoucherNumber, int PostingId);

#endregion
