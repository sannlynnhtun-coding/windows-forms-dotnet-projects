using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetNextStockNumber;

#region Data contracts

public sealed record GetNextStockNumberRequest();

public sealed record GetNextStockNumberResponse(string Id);

#endregion
