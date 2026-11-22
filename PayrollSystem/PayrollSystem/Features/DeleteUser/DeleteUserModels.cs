using System;
using System.Data;


namespace PayrollSystem.Features.DeleteUser;

#region Data contracts

public sealed record DeleteUserRequest(string Id);

public sealed record DeleteUserResponse(int Id);

#endregion
