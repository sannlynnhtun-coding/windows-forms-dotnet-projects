using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetServiceCallsReport;

#region Related declarations

public static class GetServiceCallsReportRegistration
{
    public static IServiceCollection AddGetServiceCallsReportFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.CallRecorderReport>()
        .AddTransient<GetServiceCallsReportService>();
}

#endregion
