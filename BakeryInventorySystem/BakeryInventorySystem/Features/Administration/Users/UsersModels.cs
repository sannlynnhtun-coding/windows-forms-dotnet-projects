using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Features.Administration.Users;

#region CreateUser contracts

public sealed record CreateUserRequest(string Name, string Username, string Password, string Role);

public sealed record CreateUserResponse();

#endregion

#region DeleteUser contracts

public sealed record DeleteUserRequest(string Id);

public sealed record DeleteUserResponse();

#endregion

#region GetUserDetails contracts

public sealed record GetUserDetailsRequest(string Id);

public sealed record GetUserDetailsResponse(DataTable Table);

#endregion

#region GetUsers contracts

public sealed record GetUsersRequest(string Search);

public sealed record GetUsersResponse(DataTable Table);

#endregion

#region UpdateUser contracts

public sealed record UpdateUserRequest(string Id, string Name, string Username, string Password, string Role);

public sealed record UpdateUserResponse();

#endregion
