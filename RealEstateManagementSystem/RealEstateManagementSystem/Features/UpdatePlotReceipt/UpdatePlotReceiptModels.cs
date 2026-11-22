using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdatePlotReceipt;

#region Data contracts

public sealed record UpdatePlotReceiptRequest(
    string ConnectionString,
    int Id,
    int PlotId,
    int InstallmentNumber,
    string Amount,
    DateTime Date,
    string PaymentMode,
    string ChequeNumber,
    DateTime ChequeDate,
    string Extra);

public sealed record UpdatePlotReceiptResponse(int Id);

#endregion
