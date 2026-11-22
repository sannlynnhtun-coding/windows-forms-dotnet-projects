using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetNextStudentNumber;

#region Data contracts

public sealed record GetNextStudentNumberRequest();

public sealed record GetNextStudentNumberResponse(string Id);

#endregion
