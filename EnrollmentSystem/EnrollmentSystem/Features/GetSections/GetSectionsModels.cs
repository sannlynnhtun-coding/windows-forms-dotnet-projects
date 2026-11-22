using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetSections;

#region Data contracts

public sealed record GetSectionsRequest(string Search);

public sealed record GetSectionsResponse(DataTable Table);

#endregion
