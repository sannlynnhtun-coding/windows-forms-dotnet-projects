using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.RecordPlotReceipt;

#region Data contracts

public sealed record RecordPlotReceiptRequest(
    string ConnectionString,
    int PlotId,
    int InstallmentNumber,
    string Amount,
    DateTime Date,
    string PaymentMode,
    string ChequeNumber,
    DateTime ChequeDate,
    string Extra);

public sealed record RecordPlotReceiptResponse(int Id);

#endregion
