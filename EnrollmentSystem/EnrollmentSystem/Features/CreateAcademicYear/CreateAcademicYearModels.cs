using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.CreateAcademicYear;

#region Data contracts

public sealed record CreateAcademicYearRequest(string Name);

public sealed record CreateAcademicYearResponse();

#endregion
