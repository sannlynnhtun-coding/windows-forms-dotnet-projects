using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Catalog.Groups;

#region CreateGroup contracts

public sealed record CreateGroupRequest(string ConnectionString, string GROUPID, string GROUPNAME);

public sealed record CreateGroupResponse();

#endregion

#region DeleteGroup contracts

public sealed record DeleteGroupRequest(string ConnectionString, string GROUPID);

public sealed record DeleteGroupResponse();

#endregion

#region GetGroupEditor contracts

public sealed record GetGroupEditorRequest(string ConnectionString);

public sealed record GetGroupEditorResponse(string NextId, DataTable Table);

#endregion

#region UpdateGroup contracts

public sealed record UpdateGroupRequest(string ConnectionString, string GROUPID, string GROUPNAME);

public sealed record UpdateGroupResponse();

#endregion
