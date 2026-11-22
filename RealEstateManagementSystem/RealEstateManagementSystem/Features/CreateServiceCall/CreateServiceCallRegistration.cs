using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateServiceCall;

#region Related declarations

public static class CreateServiceCallRegistration
{
    public static IServiceCollection AddCreateServiceCallFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.CALLRECORDER>()
        .AddTransient<CreateServiceCallService>();
}

#endregion
