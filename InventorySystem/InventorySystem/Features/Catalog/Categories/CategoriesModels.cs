using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Catalog.Categories;

#region CreateCategory contracts

public sealed record CreateCategoryRequest(string Name);

public sealed record CreateCategoryResponse();

#endregion

#region DeleteCategory contracts

public sealed record DeleteCategoryRequest(string Id);

public sealed record DeleteCategoryResponse();

#endregion

#region UpdateCategory contracts

public sealed record UpdateCategoryRequest(string Id, string Name);

public sealed record UpdateCategoryResponse();

#endregion
