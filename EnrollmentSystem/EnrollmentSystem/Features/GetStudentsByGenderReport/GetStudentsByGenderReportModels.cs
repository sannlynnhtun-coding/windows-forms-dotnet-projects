using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetStudentsByGenderReport;

#region Data contracts

public sealed record GetStudentsByGenderReportRequest(string Level, string AcademicYear, string Section);

public sealed record GetStudentsByGenderReportResponse(DataTable Table);

#endregion
