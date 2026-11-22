using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

#region GetNextPlotReceiptNumber contracts

public sealed record GetNextPlotReceiptNumberRequest(string ConnectionString);

public sealed record GetNextPlotReceiptNumberResponse(int Id);

#endregion

#region GetPlotInstallmentBalance contracts

public sealed record GetPlotInstallmentBalanceRequest(string ConnectionString, int PlotId, int Number);

public sealed record GetPlotInstallmentBalanceResponse(DateTime Date, int Amount, int Paid, int Remaining);

#endregion

#region GetPlotReceiptReport contracts

public sealed record GetPlotReceiptReportRequest(string ConnectionString, int Id);

public sealed record GetPlotReceiptReportResponse(DataSet Data);

#endregion

#region GetPlotReceipts contracts

public sealed record GetPlotReceiptsRequest(string ConnectionString, bool UseDateRange, DateTime From, DateTime To);

public sealed record GetPlotReceiptsResponse(DataTable Table);

#endregion

#region GetUnpaidPlotInstallments contracts

public sealed record GetUnpaidPlotInstallmentsRequest(string ConnectionString, int PlotId);

public sealed record GetUnpaidPlotInstallmentsResponse(DataTable Table);

#endregion

#region RecordPlotReceipt contracts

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

#region UpdatePlotReceipt contracts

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
