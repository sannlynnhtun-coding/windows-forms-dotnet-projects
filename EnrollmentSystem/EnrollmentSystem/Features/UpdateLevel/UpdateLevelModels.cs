using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.UpdateLevel;

#region Data contracts

public sealed record UpdateLevelRequest(string Id, string Name);

public sealed record UpdateLevelResponse();

#endregion
