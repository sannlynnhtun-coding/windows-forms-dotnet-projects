using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Units;

#region Related declarations

public static class CreateUnitRegistration
{
    public static IServiceCollection AddCreateUnitFeature(this IServiceCollection services) => services.AddTransient<UnitsCreateUnitService>();
}

#endregion
