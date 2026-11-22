using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.CreateLeave;

#region Data contracts

public sealed record CreateLeaveRequest(string LEAVEID, string EMPID, DateTime APPDATE, DateTime RESDATE, string TYPE);

public sealed record CreateLeaveResponse(int AffectedRows);

#endregion
