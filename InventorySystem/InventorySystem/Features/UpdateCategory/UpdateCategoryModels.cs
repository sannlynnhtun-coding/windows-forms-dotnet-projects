using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.UpdateCategory;

#region Data contracts

public sealed record UpdateCategoryRequest(string Id, string Name);

public sealed record UpdateCategoryResponse();

#endregion
