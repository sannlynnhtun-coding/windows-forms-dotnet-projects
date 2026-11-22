using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Reports.EnrollmentReports;

#region Related declarations

public static class GetEnrollmentChartReportRegistration
{
    public static IServiceCollection AddGetEnrollmentChartReportFeature(this IServiceCollection services) => services.AddTransient<EnrollmentReportsGetEnrollmentChartReportService>();
}

#endregion
