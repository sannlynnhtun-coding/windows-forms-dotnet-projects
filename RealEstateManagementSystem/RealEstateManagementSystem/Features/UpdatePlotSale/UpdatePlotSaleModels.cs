using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdatePlotSale;

#region Data contracts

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
