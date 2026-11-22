using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Features.Leave.LeaveApplications;

#region ApplyLeave contracts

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

#region GetLeaveApplicants contracts

public sealed record GetLeaveApplicantsRequest();

public sealed record GetLeaveApplicantsResponse(DataTable Table);

#endregion

#region GetLeaveEmployee contracts

public sealed record GetLeaveEmployeeRequest(string Id);

public sealed record GetLeaveEmployeeResponse(DataTable Table);

#endregion

#region GetNextLeaveNumber contracts

public sealed record GetNextLeaveNumberRequest();

public sealed record GetNextLeaveNumberResponse(string Id);

#endregion
