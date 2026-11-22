using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetLevels;

#region Data contracts

public sealed record GetLevelsRequest(string Search);

public sealed record GetLevelsResponse(DataTable Table);

#endregion
