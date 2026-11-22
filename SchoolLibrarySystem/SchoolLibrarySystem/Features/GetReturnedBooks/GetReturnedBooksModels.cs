using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.GetReturnedBooks;

#region Data contracts

public sealed record GetReturnedBooksRequest(string Search);

public sealed record GetReturnedBooksResponse(DataTable Table);

#endregion
