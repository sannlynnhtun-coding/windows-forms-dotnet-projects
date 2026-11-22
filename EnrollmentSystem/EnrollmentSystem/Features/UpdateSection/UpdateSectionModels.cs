using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.UpdateSection;

#region Data contracts

public sealed record UpdateSectionRequest(string Id, string Name, string Level);

public sealed record UpdateSectionResponse();

#endregion
