using System;
using System.Data;


namespace PayrollSystem.Features.UpdateUser;

#region Data contracts

public sealed record UpdateUserRequest(string Id, string Name, string Username, string Password);

public sealed record UpdateUserResponse(int Id);

#endregion
