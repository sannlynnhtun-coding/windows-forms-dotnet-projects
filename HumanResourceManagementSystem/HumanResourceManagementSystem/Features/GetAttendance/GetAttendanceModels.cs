using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetAttendance;

#region Data contracts

public sealed record GetAttendanceRequest();

public sealed record GetAttendanceResponse(DataTable Table);

#endregion
