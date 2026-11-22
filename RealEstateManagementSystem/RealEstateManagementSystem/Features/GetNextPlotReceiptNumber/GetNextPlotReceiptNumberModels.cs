using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetNextPlotReceiptNumber;

#region Data contracts

public sealed record GetNextPlotReceiptNumberRequest(string ConnectionString);

public sealed record GetNextPlotReceiptNumberResponse(int Id);

#endregion
