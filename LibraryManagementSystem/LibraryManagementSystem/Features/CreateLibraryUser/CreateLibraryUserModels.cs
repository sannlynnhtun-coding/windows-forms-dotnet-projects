using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.CreateLibraryUser;

#region Data contracts

public sealed record CreateLibraryUserRequest(string Name, string Username, string Password, string Role);

public sealed record CreateLibraryUserResponse(string Username);

#endregion
