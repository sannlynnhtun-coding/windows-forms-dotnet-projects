using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Service.ServiceCalls;

#region Related declarations

public static class UpdateServiceCallRegistration
{
    public static IServiceCollection AddUpdateServiceCallFeature(this IServiceCollection services) => services.AddTransient<ServiceCallsUpdateServiceCallService>();
}

#endregion
