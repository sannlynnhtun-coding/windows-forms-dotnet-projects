using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Shared.AcademicLookups;

#region GetAcademicYears contracts

public sealed record GetAcademicYearsRequest(string Search);

public sealed record GetAcademicYearsResponse(DataTable Table);

#endregion

#region GetLevels contracts

public sealed record GetLevelsRequest(string Search);

public sealed record GetLevelsResponse(DataTable Table);

#endregion

#region GetLevelSections contracts

public sealed record GetLevelSectionsRequest(string Level);

public sealed record GetLevelSectionsResponse(DataTable Table);

#endregion
