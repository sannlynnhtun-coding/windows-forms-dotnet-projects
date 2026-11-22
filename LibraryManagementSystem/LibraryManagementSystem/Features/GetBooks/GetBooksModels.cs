using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetBooks;

#region Data contracts

public sealed record GetBooksRequest(string Search);

public sealed record GetBooksResponse(DataTable Table);

#endregion
