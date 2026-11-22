using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.CreateAttendance;

#region Data contracts

public sealed record CreateAttendanceRequest(string ATTID, string EMPID, DateTime DATETIME, string STATUS);

public sealed record CreateAttendanceResponse(int AffectedRows);

#endregion
