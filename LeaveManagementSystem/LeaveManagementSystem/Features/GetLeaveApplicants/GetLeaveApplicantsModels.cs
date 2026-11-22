using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetLeaveApplicants;

#region Data contracts

public sealed record GetLeaveApplicantsRequest();

public sealed record GetLeaveApplicantsResponse(DataTable Table);

#endregion
