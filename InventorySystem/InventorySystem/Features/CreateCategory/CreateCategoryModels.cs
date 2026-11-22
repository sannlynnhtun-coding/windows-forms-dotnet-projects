using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.CreateCategory;

#region Data contracts

public sealed record CreateCategoryRequest(string Name);

public sealed record CreateCategoryResponse();

#endregion
