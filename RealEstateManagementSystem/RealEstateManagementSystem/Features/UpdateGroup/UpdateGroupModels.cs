using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateGroup;

#region Data contracts

public sealed record UpdateGroupRequest(string ConnectionString, string GROUPID, string GROUPNAME);

public sealed record UpdateGroupResponse();

#endregion
