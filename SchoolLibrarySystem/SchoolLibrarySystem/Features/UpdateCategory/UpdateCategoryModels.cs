using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.UpdateCategory;

#region Data contracts

public sealed record UpdateCategoryRequest(string Id, string Name, string DeweyDecimal);

public sealed record UpdateCategoryResponse(string Name);

#endregion
