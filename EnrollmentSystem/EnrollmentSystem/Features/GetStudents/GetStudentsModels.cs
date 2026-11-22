using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetStudents;

#region Data contracts

public sealed record GetStudentsRequest(string Search);

public sealed record GetStudentsResponse(DataTable Table);

#endregion
