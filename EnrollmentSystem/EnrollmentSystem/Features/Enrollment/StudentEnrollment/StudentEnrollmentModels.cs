using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

#region EnrollStudent contracts

public sealed record EnrollStudentRequest(string Id, string Level, string Section, string AcademicYear);

public sealed record EnrollStudentResponse(long SchoolYearId);

#endregion

#region GetEnrolledStudents contracts

public sealed record GetEnrolledStudentsRequest(string Search);

public sealed record GetEnrolledStudentsResponse(DataTable Table);

#endregion

#region GetEnrolledSubjectsReport contracts

public sealed record GetEnrolledSubjectsReportRequest(string Id);

public sealed record GetEnrolledSubjectsReportResponse(DataTable Table);

#endregion

#region GetEnrollmentStudent contracts

public sealed record GetEnrollmentStudentRequest(string Id);

public sealed record GetEnrollmentStudentResponse(DataTable Table);

#endregion

#region GetLevelSubjects contracts

public sealed record GetLevelSubjectsRequest(string Level);

public sealed record GetLevelSubjectsResponse(DataTable Table);

#endregion
