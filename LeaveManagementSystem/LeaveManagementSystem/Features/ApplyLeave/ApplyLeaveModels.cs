using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.ApplyLeave;

#region Data contracts

public sealed record ApplyLeaveRequest(
    string EmployeeId,
    string ApplicationCode,
    string Format,
    string LeaveType,
    DateTime Start,
    DateTime End,
    DateTime TimeFrom,
    DateTime TimeTo,
    DateTime DayOff,
    string Reason);

public sealed record ApplyLeaveResponse(string ApplicationCode, decimal Days);

#endregion
