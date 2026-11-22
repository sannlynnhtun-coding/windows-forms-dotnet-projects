using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetEnrollmentStudent;

#region Data contracts

public sealed record GetEnrollmentStudentRequest(string Id);

public sealed record GetEnrollmentStudentResponse(DataTable Table);

#endregion
