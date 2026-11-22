using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetEnrollmentChartReport;

#region Related declarations

public static class GetEnrollmentChartReportRegistration
{
    public static IServiceCollection AddGetEnrollmentChartReportFeature(this IServiceCollection services) => services.AddTransient<GetEnrollmentChartReportService>();
}

#endregion
