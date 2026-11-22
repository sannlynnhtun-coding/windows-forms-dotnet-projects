using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Features.Academics.Levels;

#region CreateLevel contracts

public sealed record CreateLevelRequest(string Name);

public sealed record CreateLevelResponse();

#endregion

#region DeleteLevel contracts

public sealed record DeleteLevelRequest(string Id);

public sealed record DeleteLevelResponse();

#endregion

#region UpdateLevel contracts

public sealed record UpdateLevelRequest(string Id, string Name);

public sealed record UpdateLevelResponse();

#endregion
