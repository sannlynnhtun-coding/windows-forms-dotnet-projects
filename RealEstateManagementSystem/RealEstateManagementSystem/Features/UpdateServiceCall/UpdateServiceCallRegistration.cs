using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateServiceCall;

#region Related declarations

public static class UpdateServiceCallRegistration
{
    public static IServiceCollection AddUpdateServiceCallFeature(this IServiceCollection services) => services.AddTransient<UpdateServiceCallService>();
}

#endregion
