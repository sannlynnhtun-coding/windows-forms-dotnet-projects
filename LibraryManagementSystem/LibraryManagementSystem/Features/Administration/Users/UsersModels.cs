using System.Collections.Generic;
using System.Data;
using System;

namespace LibraryManagementSystem.Features.Administration.Users;

#region CreateLibraryUser contracts

public sealed record CreateLibraryUserRequest(string Name, string Username, string Password, string Role);

public sealed record CreateLibraryUserResponse(string Username);

#endregion

#region DeleteLibraryUser contracts

public sealed record DeleteLibraryUserRequest(string Id);

public sealed record DeleteLibraryUserResponse(int Id);

#endregion

#region GetLibraryUsers contracts

public sealed record GetLibraryUsersRequest();

public sealed record GetLibraryUsersResponse(DataTable Table);

#endregion

#region UpdateLibraryUser contracts

public sealed record UpdateLibraryUserRequest(string Id, string Name, string Username, string Password, string Role);

public sealed record UpdateLibraryUserResponse(string Username);

#endregion
