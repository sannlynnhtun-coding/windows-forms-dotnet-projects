using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.CreateCategory;

#region Data contracts

public sealed record CreateCategoryRequest(string Name, string DeweyDecimal);

public sealed record CreateCategoryResponse(string Name);

#endregion
