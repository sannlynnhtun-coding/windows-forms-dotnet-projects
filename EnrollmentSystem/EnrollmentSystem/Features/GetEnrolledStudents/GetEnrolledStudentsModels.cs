using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetEnrolledStudents;

#region Data contracts

public sealed record GetEnrolledStudentsRequest(string Search);

public sealed record GetEnrolledStudentsResponse(DataTable Table);

#endregion
