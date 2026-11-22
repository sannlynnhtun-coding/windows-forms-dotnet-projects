using System;
using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetEnrolledSubjectsReport;

#region Related declarations

public static class GetEnrolledSubjectsReportRegistration
{
    public static IServiceCollection AddGetEnrolledSubjectsReportFeature(this IServiceCollection services) => services
        .AddTransient<Func<string, EnrollmentSystem.frmPrintEnrolledSubject>>(sp => id => new(id, sp))
        .AddTransient<GetEnrolledSubjectsReportService>();
}

#endregion
