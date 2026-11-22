using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetProducts;

#region Data contracts

public sealed record GetProductsRequest(string Search);

public sealed record GetProductsResponse(DataTable Table);

#endregion
