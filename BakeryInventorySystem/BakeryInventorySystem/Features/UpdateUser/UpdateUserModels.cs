using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.UpdateUser;

#region Data contracts

public sealed record UpdateUserRequest(string Id, string Name, string Username, string Password, string Role);

public sealed record UpdateUserResponse();

#endregion
