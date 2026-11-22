using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.UpdateUnit;

#region Data contracts

public sealed record UpdateUnitRequest(string Id, string Name);

public sealed record UpdateUnitResponse();

#endregion
