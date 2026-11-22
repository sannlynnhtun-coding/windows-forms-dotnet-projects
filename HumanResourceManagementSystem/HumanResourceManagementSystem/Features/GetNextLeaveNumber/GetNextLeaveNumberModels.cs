using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetNextLeaveNumber;

#region Data contracts

public sealed record GetNextLeaveNumberRequest();

public sealed record GetNextLeaveNumberResponse(string Id);

#endregion
