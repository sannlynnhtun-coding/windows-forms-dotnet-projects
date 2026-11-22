using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Shared.LibraryLookups;

#region GetBookDetails contracts

public sealed record GetBookDetailsRequest(string AccessionNo);

public sealed record GetBookDetailsResponse(DataTable Table);

#endregion

#region GetBorrowerDetails contracts

public sealed record GetBorrowerDetailsRequest(string BorrowerId);

public sealed record GetBorrowerDetailsResponse(DataTable Table);

#endregion

#region GetCategories contracts

public sealed record GetCategoriesRequest();

public sealed record GetCategoriesResponse(DataTable Table);

#endregion
