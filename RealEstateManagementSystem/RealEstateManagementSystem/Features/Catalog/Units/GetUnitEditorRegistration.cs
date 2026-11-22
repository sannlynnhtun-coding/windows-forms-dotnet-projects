using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Units;

#region Related declarations

public static class GetUnitEditorRegistration
{
    public static IServiceCollection AddGetUnitEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.UNIT>()
        .AddTransient<UnitsGetUnitEditorService>();
}

#endregion
