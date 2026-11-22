using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.Catalog.Books;

#region CreateBook contracts

public sealed record CreateBookRequest(
    string AccessionNo,
    string Title,
    string Description,
    string Author,
    DateTime Published,
    string Publisher,
    string CategoryId,
    string DeweyDecimal,
    string BookType);

public sealed record CreateBookResponse(string AccessionNo);

#endregion

#region DeleteBook contracts

public sealed record DeleteBookRequest(string AccessionNo);

public sealed record DeleteBookResponse(string AccessionNo);

#endregion

#region GetBooks contracts

public sealed record GetBooksRequest(string Search);

public sealed record GetBooksResponse(DataTable Table);

#endregion

#region UpdateBook contracts

public sealed record UpdateBookRequest(
    string AccessionNo,
    string Title,
    string Description,
    string Author,
    DateTime Published,
    string Publisher,
    string CategoryId,
    string DeweyDecimal,
    string BookType);

public sealed record UpdateBookResponse(string AccessionNo);

#endregion
