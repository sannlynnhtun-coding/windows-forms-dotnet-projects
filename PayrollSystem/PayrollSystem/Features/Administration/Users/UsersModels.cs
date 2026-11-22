using System.Data;
using System;

namespace PayrollSystem.Features.Administration.Users;

#region CreateUser contracts

public sealed record CreateUserRequest(string Name, string Username, string Password, string UserType);

public sealed record CreateUserResponse(string Username);

#endregion

#region DeleteUser contracts

public sealed record DeleteUserRequest(string Id);

public sealed record DeleteUserResponse(int Id);

#endregion

#region GetUsers contracts

public sealed record GetUsersRequest();

public sealed record GetUsersResponse(DataTable Table);

#endregion

#region UpdateUser contracts

public sealed record UpdateUserRequest(string Id, string Name, string Username, string Password);

public sealed record UpdateUserResponse(int Id);

#endregion
