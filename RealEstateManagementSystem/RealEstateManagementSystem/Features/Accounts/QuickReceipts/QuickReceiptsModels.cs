using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Accounts.QuickReceipts;

#region GetNextQuickReceiptNumber contracts

public sealed record GetNextQuickReceiptNumberRequest(string ConnectionString);

public sealed record GetNextQuickReceiptNumberResponse(int Id);

#endregion

#region GetQuickReceiptReport contracts

public sealed record GetQuickReceiptReportRequest(string ConnectionString, int PostingId);

public sealed record GetQuickReceiptReportResponse(DataSet Data);

#endregion

#region RecordQuickReceipt contracts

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
