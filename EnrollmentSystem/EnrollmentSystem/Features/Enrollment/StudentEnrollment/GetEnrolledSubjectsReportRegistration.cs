using System;
using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

#region Related declarations

public static class GetEnrolledSubjectsReportRegistration
{
    public static IServiceCollection AddGetEnrolledSubjectsReportFeature(this IServiceCollection services) => services
        .AddTransient<Func<string, EnrollmentSystem.frmPrintEnrolledSubject>>(sp => id => new(id, sp))
        .AddTransient<StudentEnrollmentGetEnrolledSubjectsReportService>();
}

#endregion
