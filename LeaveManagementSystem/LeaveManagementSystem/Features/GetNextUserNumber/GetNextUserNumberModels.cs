using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetNextUserNumber;

#region Data contracts

public sealed record GetNextUserNumberRequest();

public sealed record GetNextUserNumberResponse(string Id);

#endregion
