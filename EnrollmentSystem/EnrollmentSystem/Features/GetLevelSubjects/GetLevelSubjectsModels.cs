using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetLevelSubjects;

#region Data contracts

public sealed record GetLevelSubjectsRequest(string Level);

public sealed record GetLevelSubjectsResponse(DataTable Table);

#endregion
