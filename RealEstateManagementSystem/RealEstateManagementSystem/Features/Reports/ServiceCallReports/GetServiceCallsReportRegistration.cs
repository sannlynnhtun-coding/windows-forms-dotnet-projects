using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Reports.ServiceCallReports;

#region Related declarations

public static class GetServiceCallsReportRegistration
{
    public static IServiceCollection AddGetServiceCallsReportFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.CallRecorderReport>()
        .AddTransient<ServiceCallReportsGetServiceCallsReportService>();
}

#endregion
