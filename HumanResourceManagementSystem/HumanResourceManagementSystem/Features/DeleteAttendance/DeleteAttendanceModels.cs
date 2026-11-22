using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.DeleteAttendance;

#region Data contracts

public sealed record DeleteAttendanceRequest(string ATTID);

public sealed record DeleteAttendanceResponse(int AffectedRows);

#endregion
