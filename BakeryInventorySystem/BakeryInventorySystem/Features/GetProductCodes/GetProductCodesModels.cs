using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetProductCodes;

#region Data contracts

public sealed record GetProductCodesRequest();

public sealed record GetProductCodesResponse(DataTable Table);

#endregion
