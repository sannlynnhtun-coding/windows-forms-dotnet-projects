using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetGroupEditor;

#region Related declarations

public static class GetGroupEditorRegistration
{
    public static IServiceCollection AddGetGroupEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.GROUP>()
        .AddTransient<GetGroupEditorService>();
}

#endregion
