using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.DeleteAcademicYear;

#region Data contracts

public sealed record DeleteAcademicYearRequest(string Id);

public sealed record DeleteAcademicYearResponse();

#endregion
