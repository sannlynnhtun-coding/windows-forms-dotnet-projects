using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.CreateLevel;

#region Data contracts

public sealed record CreateLevelRequest(string Name);

public sealed record CreateLevelResponse();

#endregion
