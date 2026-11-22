using System;
using System.Data;


namespace PayrollSystem.Features.GetUsers;

#region Data contracts

public sealed record GetUsersRequest();

public sealed record GetUsersResponse(DataTable Table);

#endregion
