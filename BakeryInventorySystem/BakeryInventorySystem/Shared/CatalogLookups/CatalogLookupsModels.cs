using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Shared.CatalogLookups;

#region GetProductCodes contracts

public sealed record GetProductCodesRequest();

public sealed record GetProductCodesResponse(DataTable Table);

#endregion

#region GetProductDetails contracts

public sealed record GetProductDetailsRequest(string Code);

public sealed record GetProductDetailsResponse(DataTable Table);

#endregion
