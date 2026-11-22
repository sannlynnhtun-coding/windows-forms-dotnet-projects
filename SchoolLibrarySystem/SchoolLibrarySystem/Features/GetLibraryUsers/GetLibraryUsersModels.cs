using System;
using System.Data;
using System.Collections.Generic;


namespace SchoolLibrarySystem.Features.GetLibraryUsers;

#region Data contracts

public sealed record GetLibraryUsersRequest();

public sealed record GetLibraryUsersResponse(DataTable Table);

#endregion
