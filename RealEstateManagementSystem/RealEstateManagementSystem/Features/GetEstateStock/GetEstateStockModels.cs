using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetEstateStock;

#region Data contracts

public sealed record GetEstateStockRequest(string ConnectionString);

public sealed record GetEstateStockResponse(DataTable Table);

#endregion
