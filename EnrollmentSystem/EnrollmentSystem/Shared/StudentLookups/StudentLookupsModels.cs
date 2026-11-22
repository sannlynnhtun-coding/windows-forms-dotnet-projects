using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Shared.StudentLookups;

#region GetStudents contracts

public sealed record GetStudentsRequest(string Search);

public sealed record GetStudentsResponse(DataTable Table);

#endregion
