using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region AddPlotInstallment contracts

public sealed record AddPlotInstallmentExisting(int Number, int Amount);

public sealed record AddPlotInstallmentRequest(
    int Balance,
    System.Collections.Generic.IReadOnlyList<AddPlotInstallmentExisting> Existing,
    string Amount,
    DateTime Date);

public sealed record AddPlotInstallmentResponse(int Number, int Amount, DateTime Date, int Total, int Remaining);

#endregion

#region CalculatePlotSale contracts

public sealed record CalculatePlotSaleRequest(string Size, string Rate, string Booking, string Agreement);

public sealed record CalculatePlotSaleResponse(int Total, int Paid, int Balance);

#endregion

#region CreatePlotSale contracts

public sealed record CreatePlotSaleInstallment(int Number, DateTime Date, int Amount);

public sealed record CreatePlotSaleRequest(
    string ConnectionString,
    string CustomerName,
    string PlotNumber,
    string SurveyNumber,
    string Size,
    string Rate,
    string Booking,
    string Agreement,
    string Extra,
    DateTime Date,
    System.Collections.Generic.IReadOnlyList<CreatePlotSaleInstallment> Installments);

public sealed record CreatePlotSaleResponse(int Id);

#endregion

#region GetNextPlotSaleNumber contracts

public sealed record GetNextPlotSaleNumberRequest(string ConnectionString);

public sealed record GetNextPlotSaleNumberResponse(int Id);

#endregion

#region GetPlotInstallments contracts

public sealed record GetPlotInstallmentsRequest(string ConnectionString, int PlotId);

public sealed record GetPlotInstallmentsResponse(DataTable Table);

#endregion

#region GetPlotSaleReport contracts

public sealed record GetPlotSaleReportRequest(string ConnectionString, int Id);

public sealed record GetPlotSaleReportResponse(DataSet Data);

#endregion

#region GetPlotSales contracts

public sealed record GetPlotSalesRequest(string ConnectionString, bool UseDateRange, DateTime From, DateTime To);

public sealed record GetPlotSalesResponse(DataTable Table);

#endregion

#region UpdatePlotSale contracts

public sealed record UpdatePlotSaleInstallment(int Number, DateTime Date, int Amount);

public sealed record UpdatePlotSaleRequest(
    string ConnectionString,
    int Id,
    string CustomerName,
    string PlotNumber,
    string SurveyNumber,
    string Size,
    string Rate,
    string Booking,
    string Agreement,
    string Extra,
    DateTime Date,
    System.Collections.Generic.IReadOnlyList<UpdatePlotSaleInstallment> Installments);

public sealed record UpdatePlotSaleResponse(int Id);

#endregion
