using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.DeleteStudent;

#region Data contracts

public sealed record DeleteStudentRequest(string Id);

public sealed record DeleteStudentResponse();

#endregion
