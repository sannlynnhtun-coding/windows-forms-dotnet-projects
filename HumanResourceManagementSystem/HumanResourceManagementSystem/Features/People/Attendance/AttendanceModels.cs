using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.People.Attendance;

#region CreateAttendance contracts

public sealed record CreateAttendanceRequest(string ATTID, string EMPID, DateTime DATETIME, string STATUS);

public sealed record CreateAttendanceResponse(int AffectedRows);

#endregion

#region DeleteAttendance contracts

public sealed record DeleteAttendanceRequest(string ATTID);

public sealed record DeleteAttendanceResponse(int AffectedRows);

#endregion

#region GetAttendance contracts

public sealed record GetAttendanceRequest();

public sealed record GetAttendanceResponse(DataTable Table);

#endregion

#region GetAttendanceDetails contracts

public sealed record GetAttendanceDetailsRequest(string Search);

public sealed record GetAttendanceDetailsResponse(DataTable Table);

#endregion

#region GetNextAttendanceNumber contracts

public sealed record GetNextAttendanceNumberRequest();

public sealed record GetNextAttendanceNumberResponse(string Id);

#endregion

#region UpdateAttendance contracts

public sealed record UpdateAttendanceRequest(string ATTID, string EMPID, DateTime DATETIME, string STATUS);

public sealed record UpdateAttendanceResponse(int AffectedRows);

#endregion
