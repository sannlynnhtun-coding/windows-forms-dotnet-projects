using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.GetBorrowerDetails;

#region Data contracts

public sealed record GetBorrowerDetailsRequest(string BorrowerId);

public sealed record GetBorrowerDetailsResponse(DataTable Table);

#endregion
