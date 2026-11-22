using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.DeletePosition;

#region Data contracts

public sealed record DeletePositionRequest(string Id);

public sealed record DeletePositionResponse();

#endregion
