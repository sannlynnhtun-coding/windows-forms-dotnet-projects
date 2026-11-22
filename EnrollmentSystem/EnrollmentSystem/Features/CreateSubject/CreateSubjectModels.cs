using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.CreateSubject;

#region Data contracts

public sealed record CreateSubjectRequest(string Code, string Description, string Level);

public sealed record CreateSubjectResponse();

#endregion
