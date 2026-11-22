using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Service.ServiceCalls;

#region Related declarations

public static class GetNextServiceCallNumberRegistration
{
    public static IServiceCollection AddGetNextServiceCallNumberFeature(this IServiceCollection services) => services.AddTransient<ServiceCallsGetNextServiceCallNumberService>();
}

#endregion
