using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetStudentDetails;

#region Data contracts

public sealed record GetStudentDetailsRequest(string Id);

public sealed record GetStudentDetailsResponse(DataTable Table);

#endregion
