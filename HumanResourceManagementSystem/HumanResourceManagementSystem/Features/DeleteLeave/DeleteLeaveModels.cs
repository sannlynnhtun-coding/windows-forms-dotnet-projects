using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.DeleteLeave;

#region Data contracts

public sealed record DeleteLeaveRequest(string LEAVEID);

public sealed record DeleteLeaveResponse(int AffectedRows);

#endregion
