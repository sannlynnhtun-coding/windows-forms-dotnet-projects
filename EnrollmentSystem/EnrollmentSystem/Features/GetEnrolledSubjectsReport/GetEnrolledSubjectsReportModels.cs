using System;
using System.Data;
using System.Collections.Generic;


namespace EnrollmentSystem.Features.GetEnrolledSubjectsReport;

#region Data contracts

public sealed record GetEnrolledSubjectsReportRequest(string Id);

public sealed record GetEnrolledSubjectsReportResponse(DataTable Table);

#endregion
