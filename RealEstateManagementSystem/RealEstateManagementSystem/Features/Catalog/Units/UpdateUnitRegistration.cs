using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Units;

#region Related declarations

public static class UpdateUnitRegistration
{
    public static IServiceCollection AddUpdateUnitFeature(this IServiceCollection services) => services.AddTransient<UnitsUpdateUnitService>();
}

#endregion
