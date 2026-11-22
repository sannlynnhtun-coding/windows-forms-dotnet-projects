using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.CreateUser;

#region Data contracts

public sealed record CreateUserRequest(string Name, string Username, string Password, string Role);

public sealed record CreateUserResponse();

#endregion
