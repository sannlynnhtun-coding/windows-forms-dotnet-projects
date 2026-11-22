using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetUnits;

#region Data contracts

public sealed record GetUnitsRequest();

public sealed record GetUnitsResponse(DataTable Table);

#endregion
