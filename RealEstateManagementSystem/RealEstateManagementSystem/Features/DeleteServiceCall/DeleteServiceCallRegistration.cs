using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteServiceCall;

#region Related declarations

public static class DeleteServiceCallRegistration
{
    public static IServiceCollection AddDeleteServiceCallFeature(this IServiceCollection services) => services.AddTransient<DeleteServiceCallService>();
}

#endregion
