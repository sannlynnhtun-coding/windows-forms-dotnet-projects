using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.UpdateSubject;

#region Data contracts

public sealed record UpdateSubjectRequest(string Id, string Code, string Description, string Level);

public sealed record UpdateSubjectResponse();

#endregion
