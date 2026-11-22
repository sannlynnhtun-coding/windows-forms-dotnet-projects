using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.UpdateUser;

#region Data contracts

public sealed record UpdateUserRequest(
    string Id,
    string Name,
    string Username,
    string Password,
    string ConfirmPassword,
    string Role);

public sealed record UpdateUserResponse(int Id);

#endregion
