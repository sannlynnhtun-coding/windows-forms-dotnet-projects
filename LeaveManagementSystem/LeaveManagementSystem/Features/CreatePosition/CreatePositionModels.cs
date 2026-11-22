using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.CreatePosition;

#region Data contracts

public sealed record CreatePositionRequest(string Name);

public sealed record CreatePositionResponse();

#endregion
