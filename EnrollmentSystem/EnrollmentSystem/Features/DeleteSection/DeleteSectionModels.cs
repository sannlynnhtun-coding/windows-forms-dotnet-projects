using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.DeleteSection;

#region Data contracts

public sealed record DeleteSectionRequest(string Id);

public sealed record DeleteSectionResponse();

#endregion
