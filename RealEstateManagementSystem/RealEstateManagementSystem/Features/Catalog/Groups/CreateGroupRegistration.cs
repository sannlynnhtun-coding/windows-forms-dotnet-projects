using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Groups;

#region Related declarations

public static class CreateGroupRegistration
{
    public static IServiceCollection AddCreateGroupFeature(this IServiceCollection services) => services.AddTransient<GroupsCreateGroupService>();
}

#endregion
