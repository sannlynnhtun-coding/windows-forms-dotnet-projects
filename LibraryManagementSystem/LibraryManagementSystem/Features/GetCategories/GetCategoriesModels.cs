using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetCategories;

#region Data contracts

public sealed record GetCategoriesRequest();

public sealed record GetCategoriesResponse(DataTable Table);

#endregion
