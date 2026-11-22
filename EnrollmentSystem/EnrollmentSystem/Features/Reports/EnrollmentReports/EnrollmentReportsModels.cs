using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Features.Reports.EnrollmentReports;

#region GetEnrollmentChartReport contracts

public sealed record GetEnrollmentChartReportRequest();

public sealed record GetEnrollmentChartReportResponse(DataTable Table);

#endregion

#region GetStudentsByGenderReport contracts

public sealed record GetStudentsByGenderReportRequest(string Level, string AcademicYear, string Section);

public sealed record GetStudentsByGenderReportResponse(DataTable Table);

#endregion
