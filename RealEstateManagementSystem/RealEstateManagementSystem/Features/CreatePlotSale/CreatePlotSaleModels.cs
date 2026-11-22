using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreatePlotSale;

#region Data contracts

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
