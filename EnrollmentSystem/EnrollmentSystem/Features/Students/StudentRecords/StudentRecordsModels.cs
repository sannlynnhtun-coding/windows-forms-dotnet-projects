using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Features.Students.StudentRecords;

#region CalculateStudentAge contracts

public sealed record CalculateStudentAgeRequest(DateTime BirthDate);

public sealed record CalculateStudentAgeResponse(int Age);

#endregion

#region CreateStudent contracts

public sealed record CreateStudentRequest(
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

public sealed record CreateStudentResponse();

#endregion

#region DeleteStudent contracts

public sealed record DeleteStudentRequest(string Id);

public sealed record DeleteStudentResponse();

#endregion

#region GetNextStudentNumber contracts

public sealed record GetNextStudentNumberRequest();

public sealed record GetNextStudentNumberResponse(string Id);

#endregion

#region GetStudentDetails contracts

public sealed record GetStudentDetailsRequest(string Id);

public sealed record GetStudentDetailsResponse(DataTable Table);

#endregion

#region UpdateStudent contracts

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
