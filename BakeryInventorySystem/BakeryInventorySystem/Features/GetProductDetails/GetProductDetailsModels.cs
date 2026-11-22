using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetProductDetails;

#region Data contracts

public sealed record GetProductDetailsRequest(string Code);

public sealed record GetProductDetailsResponse(DataTable Table);

#endregion
