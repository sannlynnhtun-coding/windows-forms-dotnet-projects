using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Features.Academics.Sections;

#region CreateSection contracts

public sealed record CreateSectionRequest(string Name, string Level);

public sealed record CreateSectionResponse();

#endregion

#region DeleteSection contracts

public sealed record DeleteSectionRequest(string Id);

public sealed record DeleteSectionResponse();

#endregion

#region GetSections contracts

public sealed record GetSectionsRequest(string Search);

public sealed record GetSectionsResponse(DataTable Table);

#endregion

#region UpdateSection contracts

public sealed record UpdateSectionRequest(string Id, string Name, string Level);

public sealed record UpdateSectionResponse();

#endregion
