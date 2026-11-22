using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteGroup;

#region Related declarations

public static class DeleteGroupRegistration
{
    public static IServiceCollection AddDeleteGroupFeature(this IServiceCollection services) => services.AddTransient<DeleteGroupService>();
}

#endregion
