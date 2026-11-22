using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.CreateBook;

#region Data contracts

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
