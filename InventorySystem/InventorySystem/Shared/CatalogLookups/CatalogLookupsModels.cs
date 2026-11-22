using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Shared.CatalogLookups;

#region GetCategories contracts

public sealed record GetCategoriesRequest();

public sealed record GetCategoriesResponse(DataTable Table);

#endregion

#region GetUnits contracts

public sealed record GetUnitsRequest();

public sealed record GetUnitsResponse(DataTable Table);

#endregion
