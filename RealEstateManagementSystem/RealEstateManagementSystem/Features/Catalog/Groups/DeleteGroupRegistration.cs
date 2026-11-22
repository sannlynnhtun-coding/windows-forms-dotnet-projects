using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Groups;

#region Related declarations

public static class DeleteGroupRegistration
{
    public static IServiceCollection AddDeleteGroupFeature(this IServiceCollection services) => services.AddTransient<GroupsDeleteGroupService>();
}

#endregion
