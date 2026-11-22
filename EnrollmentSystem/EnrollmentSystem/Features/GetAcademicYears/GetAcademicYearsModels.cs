using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetAcademicYears;

#region Data contracts

public sealed record GetAcademicYearsRequest(string Search);

public sealed record GetAcademicYearsResponse(DataTable Table);

#endregion
