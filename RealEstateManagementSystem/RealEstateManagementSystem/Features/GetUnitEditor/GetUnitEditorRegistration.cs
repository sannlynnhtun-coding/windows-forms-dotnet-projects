using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetUnitEditor;

#region Related declarations

public static class GetUnitEditorRegistration
{
    public static IServiceCollection AddGetUnitEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.UNIT>()
        .AddTransient<GetUnitEditorService>();
}

#endregion
