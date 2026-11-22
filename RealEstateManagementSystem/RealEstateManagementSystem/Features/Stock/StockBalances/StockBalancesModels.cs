using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Stock.StockBalances;

#region GetEstateStock contracts

public sealed record GetEstateStockRequest(string ConnectionString);

public sealed record GetEstateStockResponse(DataTable Table);

#endregion
