using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateGroup;

#region Related declarations

public static class CreateGroupRegistration
{
    public static IServiceCollection AddCreateGroupFeature(this IServiceCollection services) => services.AddTransient<CreateGroupService>();
}

#endregion
