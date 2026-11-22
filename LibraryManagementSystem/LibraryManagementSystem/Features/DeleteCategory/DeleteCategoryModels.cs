using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.DeleteCategory;

#region Data contracts

public sealed record DeleteCategoryRequest(string Id);

public sealed record DeleteCategoryResponse(int Id);

#endregion
