using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetSubjectDetails;

#region Data contracts

public sealed record GetSubjectDetailsRequest(string Id);

public sealed record GetSubjectDetailsResponse(DataTable Table);

#endregion
