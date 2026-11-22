using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Groups;

#region Related declarations

public static class GetGroupEditorRegistration
{
    public static IServiceCollection AddGetGroupEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.GROUP>()
        .AddTransient<GroupsGetGroupEditorService>();
}

#endregion
