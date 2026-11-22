using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.UpdateLeave;

#region Data contracts

public sealed record UpdateLeaveRequest(string LEAVEID, string EMPID, DateTime APPDATE, DateTime RESDATE, string TYPE);

public sealed record UpdateLeaveResponse(int AffectedRows);

#endregion
