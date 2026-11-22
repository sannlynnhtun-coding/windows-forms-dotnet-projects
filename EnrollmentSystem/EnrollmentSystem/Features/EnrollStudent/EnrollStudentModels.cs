using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.EnrollStudent;

#region Data contracts

public sealed record EnrollStudentRequest(string Id, string Level, string Section, string AcademicYear);

public sealed record EnrollStudentResponse(long SchoolYearId);

#endregion
