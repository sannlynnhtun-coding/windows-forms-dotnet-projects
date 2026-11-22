using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Reports.EnrollmentReports;

#region Related declarations

public static class GetStudentsByGenderReportRegistration
{
    public static IServiceCollection AddGetStudentsByGenderReportFeature(this IServiceCollection services) => services.AddTransient<EnrollmentReportsGetStudentsByGenderReportService>();
}

#endregion
