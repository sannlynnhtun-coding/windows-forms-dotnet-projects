using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetLevelSections;

#region Data contracts

public sealed record GetLevelSectionsRequest(string Level);

public sealed record GetLevelSectionsResponse(DataTable Table);

#endregion
