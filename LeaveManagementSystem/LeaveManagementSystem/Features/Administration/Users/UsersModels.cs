using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Features.Administration.Users;

#region CreateUser contracts

public sealed record CreateUserRequest(
    string Id,
    string Name,
    string Username,
    string Password,
    string ConfirmPassword,
    string Role);

public sealed record CreateUserResponse(int Id);

#endregion

#region DeleteUser contracts

public sealed record DeleteUserRequest(string Id);

public sealed record DeleteUserResponse(int Id);

#endregion

#region GetNextUserNumber contracts

public sealed record GetNextUserNumberRequest();

public sealed record GetNextUserNumberResponse(string Id);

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

public sealed record UpdateUserRequest(
    string Id,
    string Name,
    string Username,
    string Password,
    string ConfirmPassword,
    string Role);

public sealed record UpdateUserResponse(int Id);

#endregion
