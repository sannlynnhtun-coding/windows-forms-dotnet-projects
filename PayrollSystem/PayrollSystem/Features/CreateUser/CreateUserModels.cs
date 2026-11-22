using System;
using System.Data;


namespace PayrollSystem.Features.CreateUser;

#region Data contracts

public sealed record CreateUserRequest(string Name, string Username, string Password, string UserType);

public sealed record CreateUserResponse(string Username);

#endregion
