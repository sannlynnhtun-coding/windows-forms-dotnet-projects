using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.UpdateBook;

#region Data contracts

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
