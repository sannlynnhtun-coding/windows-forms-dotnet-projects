using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

#region CreateLeave contracts

public sealed record CreateLeaveRequest(string LEAVEID, string EMPID, DateTime APPDATE, DateTime RESDATE, string TYPE);

public sealed record CreateLeaveResponse(int AffectedRows);

#endregion

#region DeleteLeave contracts

public sealed record DeleteLeaveRequest(string LEAVEID);

public sealed record DeleteLeaveResponse(int AffectedRows);

#endregion

#region FindLeaves contracts

public sealed record FindLeavesRequest(string LEAVEID);

public sealed record FindLeavesResponse(DataTable Table);

#endregion

#region GetLeaveDetails contracts

public sealed record GetLeaveDetailsRequest(string Search);

public sealed record GetLeaveDetailsResponse(DataTable Table);

#endregion

#region GetLeaves contracts

public sealed record GetLeavesRequest();

public sealed record GetLeavesResponse(DataTable Table);

#endregion

#region GetNextLeaveNumber contracts

public sealed record GetNextLeaveNumberRequest();

public sealed record GetNextLeaveNumberResponse(string Id);

#endregion

#region UpdateLeave contracts

public sealed record UpdateLeaveRequest(string LEAVEID, string EMPID, DateTime APPDATE, DateTime RESDATE, string TYPE);

public sealed record UpdateLeaveResponse(int AffectedRows);

#endregion
