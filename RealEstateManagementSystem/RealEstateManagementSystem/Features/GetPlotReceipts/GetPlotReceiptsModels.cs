using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetPlotReceipts;

#region Data contracts

public sealed record GetPlotReceiptsRequest(string ConnectionString, bool UseDateRange, DateTime From, DateTime To);

public sealed record GetPlotReceiptsResponse(DataTable Table);

#endregion
