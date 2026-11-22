using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Features.Academics.AcademicYears;

#region CreateAcademicYear contracts

public sealed record CreateAcademicYearRequest(string Name);

public sealed record CreateAcademicYearResponse();

#endregion

#region DeleteAcademicYear contracts

public sealed record DeleteAcademicYearRequest(string Id);

public sealed record DeleteAcademicYearResponse();

#endregion

#region UpdateAcademicYear contracts

public sealed record UpdateAcademicYearRequest(string Id, string Name);

public sealed record UpdateAcademicYearResponse();

#endregion
