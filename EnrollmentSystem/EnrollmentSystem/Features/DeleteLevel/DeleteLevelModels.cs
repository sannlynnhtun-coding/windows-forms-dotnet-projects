using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.DeleteLevel;

#region Data contracts

public sealed record DeleteLevelRequest(string Id);

public sealed record DeleteLevelResponse();

#endregion
