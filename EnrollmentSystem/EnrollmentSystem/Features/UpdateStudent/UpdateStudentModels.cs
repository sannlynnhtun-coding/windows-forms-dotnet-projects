using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.UpdateStudent;

#region Data contracts

public sealed record UpdateStudentRequest(
    string Id,
    string FirstName,
    string LastName,
    string MiddleName,
    string Gender,
    DateTime BirthDate,
    string BirthPlace,
    string Address,
    string Guardian,
    string GuardianAddress,
    string GuardianTelephone,
    string LastSchool,
    string Height,
    string Weight,
    bool BirthCertificate,
    bool Picture,
    bool ReportCard,
    bool TransferCertificate);

public sealed record UpdateStudentResponse();

#endregion
