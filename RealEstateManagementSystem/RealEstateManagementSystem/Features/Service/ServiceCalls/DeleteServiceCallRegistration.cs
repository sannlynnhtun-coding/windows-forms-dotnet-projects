using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Service.ServiceCalls;

#region Related declarations

public static class DeleteServiceCallRegistration
{
    public static IServiceCollection AddDeleteServiceCallFeature(this IServiceCollection services) => services.AddTransient<ServiceCallsDeleteServiceCallService>();
}

#endregion
