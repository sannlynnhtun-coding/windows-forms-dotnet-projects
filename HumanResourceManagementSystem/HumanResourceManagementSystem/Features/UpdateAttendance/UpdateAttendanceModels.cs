using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.UpdateAttendance;

#region Data contracts

public sealed record UpdateAttendanceRequest(string ATTID, string EMPID, DateTime DATETIME, string STATUS);

public sealed record UpdateAttendanceResponse(int AffectedRows);

#endregion
