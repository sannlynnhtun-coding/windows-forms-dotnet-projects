using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Features.People.Positions;

#region CreatePosition contracts

public sealed record CreatePositionRequest(string Name);

public sealed record CreatePositionResponse();

#endregion

#region DeletePosition contracts

public sealed record DeletePositionRequest(string Id);

public sealed record DeletePositionResponse();

#endregion

#region UpdatePosition contracts

public sealed record UpdatePositionRequest(string Id, string Name);

public sealed record UpdatePositionResponse();

#endregion
