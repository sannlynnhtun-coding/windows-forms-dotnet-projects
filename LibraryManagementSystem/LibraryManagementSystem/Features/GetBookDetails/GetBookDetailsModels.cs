using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetBookDetails;

#region Data contracts

public sealed record GetBookDetailsRequest(string AccessionNo);

public sealed record GetBookDetailsResponse(DataTable Table);

#endregion
