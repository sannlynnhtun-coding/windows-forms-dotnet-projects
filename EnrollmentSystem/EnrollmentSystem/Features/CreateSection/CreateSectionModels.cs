using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.CreateSection;

#region Data contracts

public sealed record CreateSectionRequest(string Name, string Level);

public sealed record CreateSectionResponse();

#endregion
