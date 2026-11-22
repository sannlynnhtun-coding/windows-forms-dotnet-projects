using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetNextAttendanceNumber;

#region Data contracts

public sealed record GetNextAttendanceNumberRequest();

public sealed record GetNextAttendanceNumberResponse(string Id);

#endregion
