using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotInstallmentBalance;

#region Data contracts

public sealed record GetPlotInstallmentBalanceRequest(string ConnectionString, int PlotId, int Number);

public sealed record GetPlotInstallmentBalanceResponse(DateTime Date, int Amount, int Paid, int Remaining);

#endregion
