using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.CreateUser;

#region Data contracts

public sealed record CreateUserRequest(string UID, string UEID, string USERNAME, string PASSWORD);

public sealed record CreateUserResponse(int AffectedRows);

#endregion
