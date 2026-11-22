using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetNextProductNumber;

#region Data contracts

public sealed record GetNextProductNumberRequest();

public sealed record GetNextProductNumberResponse(string Id);

#endregion
