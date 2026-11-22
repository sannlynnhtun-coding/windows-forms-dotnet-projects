using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateGroup;

#region Data contracts

public sealed record CreateGroupRequest(string ConnectionString, string GROUPID, string GROUPNAME);

public sealed record CreateGroupResponse();

#endregion
