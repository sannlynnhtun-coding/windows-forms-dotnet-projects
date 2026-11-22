using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Catalog.Units;

#region CreateUnit contracts

public sealed record CreateUnitRequest(string Name);

public sealed record CreateUnitResponse();

#endregion

#region DeleteUnit contracts

public sealed record DeleteUnitRequest(string Id);

public sealed record DeleteUnitResponse();

#endregion

#region UpdateUnit contracts

public sealed record UpdateUnitRequest(string Id, string Name);

public sealed record UpdateUnitResponse();

#endregion
