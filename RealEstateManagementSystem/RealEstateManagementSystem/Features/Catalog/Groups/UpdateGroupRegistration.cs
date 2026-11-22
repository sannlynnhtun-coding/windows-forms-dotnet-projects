using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Groups;

#region Related declarations

public static class UpdateGroupRegistration
{
    public static IServiceCollection AddUpdateGroupFeature(this IServiceCollection services) => services.AddTransient<GroupsUpdateGroupService>();
}

#endregion
