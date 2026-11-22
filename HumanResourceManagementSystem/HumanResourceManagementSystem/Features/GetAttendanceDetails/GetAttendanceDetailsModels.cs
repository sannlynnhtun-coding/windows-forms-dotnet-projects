using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetAttendanceDetails;

#region Data contracts

public sealed record GetAttendanceDetailsRequest(string Search);

public sealed record GetAttendanceDetailsResponse(DataTable Table);

#endregion
