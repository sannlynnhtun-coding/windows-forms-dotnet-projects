using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetUsers;

#region Data contracts

public sealed record GetUsersRequest(string Search);

public sealed record GetUsersResponse(DataTable Table);

#endregion
