using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.DeleteBook;

#region Data contracts

public sealed record DeleteBookRequest(string AccessionNo);

public sealed record DeleteBookResponse(string AccessionNo);

#endregion
