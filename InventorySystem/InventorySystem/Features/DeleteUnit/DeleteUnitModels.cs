using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.DeleteUnit;

#region Data contracts

public sealed record DeleteUnitRequest(string Id);

public sealed record DeleteUnitResponse();

#endregion
