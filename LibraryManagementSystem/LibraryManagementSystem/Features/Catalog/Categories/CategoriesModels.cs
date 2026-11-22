using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.Catalog.Categories;

#region CreateCategory contracts

public sealed record CreateCategoryRequest(string Name, string DeweyDecimal);

public sealed record CreateCategoryResponse(string Name);

#endregion

#region DeleteCategory contracts

public sealed record DeleteCategoryRequest(string Id);

public sealed record DeleteCategoryResponse(int Id);

#endregion

#region UpdateCategory contracts

public sealed record UpdateCategoryRequest(string Id, string Name, string DeweyDecimal);

public sealed record UpdateCategoryResponse(string Name);

#endregion
