using System;
using System.Data;
using System.Collections.Generic;


namespace LibraryManagementSystem.Features.UpdateLibraryUser;

#region Data contracts

public sealed record UpdateLibraryUserRequest(string Id, string Name, string Username, string Password, string Role);

public sealed record UpdateLibraryUserResponse(string Username);

#endregion
