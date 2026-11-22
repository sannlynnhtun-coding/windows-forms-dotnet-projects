using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetSubjects;

#region Data contracts

public sealed record GetSubjectsRequest(string Search);

public sealed record GetSubjectsResponse(DataTable Table);

#endregion
