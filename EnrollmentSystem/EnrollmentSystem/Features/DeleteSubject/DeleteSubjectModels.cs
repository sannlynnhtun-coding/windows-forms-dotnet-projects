using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.DeleteSubject;

#region Data contracts

public sealed record DeleteSubjectRequest(string Id);

public sealed record DeleteSubjectResponse();

#endregion
