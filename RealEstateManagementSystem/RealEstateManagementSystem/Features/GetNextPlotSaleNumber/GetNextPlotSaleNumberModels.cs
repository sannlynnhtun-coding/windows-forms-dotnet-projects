using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextPlotSaleNumber;

#region Data contracts

public sealed record GetNextPlotSaleNumberRequest(string ConnectionString);

public sealed record GetNextPlotSaleNumberResponse(int Id);

#endregion
