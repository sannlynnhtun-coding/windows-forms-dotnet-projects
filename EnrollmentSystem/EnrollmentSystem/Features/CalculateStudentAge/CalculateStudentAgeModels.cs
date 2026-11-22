using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.CalculateStudentAge;

#region Data contracts

public sealed record CalculateStudentAgeRequest(DateTime BirthDate);

public sealed record CalculateStudentAgeResponse(int Age);

#endregion
