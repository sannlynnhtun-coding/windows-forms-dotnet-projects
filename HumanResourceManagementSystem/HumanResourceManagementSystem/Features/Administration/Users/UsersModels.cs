using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.Administration.Users;

#region CreateUser contracts

public sealed record CreateUserRequest(string UID, string UEID, string USERNAME, string PASSWORD);

public sealed record CreateUserResponse(int AffectedRows);

#endregion

#region GetUserDetails contracts

public sealed record GetUserDetailsRequest(string Search);

public sealed record GetUserDetailsResponse(DataTable Table);

#endregion

#region UpdateUser contracts

public sealed record UpdateUserRequest(string UID, string USERNAME, string PASSWORD);

public sealed record UpdateUserResponse(int AffectedRows);

#endregion
