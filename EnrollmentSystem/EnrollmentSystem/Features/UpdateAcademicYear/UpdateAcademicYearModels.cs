using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.UpdateAcademicYear;

#region Data contracts

public sealed record UpdateAcademicYearRequest(string Id, string Name);

public sealed record UpdateAcademicYearResponse();

#endregion
