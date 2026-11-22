using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.CreateUser;

#region Data contracts

public sealed record CreateUserRequest(
    string Id,
    string Name,
    string Username,
    string Password,
    string ConfirmPassword,
    string Role);

public sealed record CreateUserResponse(int Id);

#endregion
