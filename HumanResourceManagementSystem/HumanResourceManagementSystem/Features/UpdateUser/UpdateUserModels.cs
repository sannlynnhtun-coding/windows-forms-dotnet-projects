using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.UpdateUser;

#region Data contracts

public sealed record UpdateUserRequest(string UID, string USERNAME, string PASSWORD);

public sealed record UpdateUserResponse(int AffectedRows);

#endregion
