using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.UpdatePosition;

#region Data contracts

public sealed record UpdatePositionRequest(string Id, string Name);

public sealed record UpdatePositionResponse();

#endregion
