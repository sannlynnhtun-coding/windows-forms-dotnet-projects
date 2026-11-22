using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.DeleteGroup;

#region Data contracts

public sealed record DeleteGroupRequest(string ConnectionString, string GROUPID);

public sealed record DeleteGroupResponse();

#endregion
