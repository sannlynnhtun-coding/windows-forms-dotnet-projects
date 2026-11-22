using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.CreateUnit;

#region Data contracts

public sealed record CreateUnitRequest(string Name);

public sealed record CreateUnitResponse();

#endregion
