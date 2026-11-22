using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Units;

#region Related declarations

public static class DeleteUnitRegistration
{
    public static IServiceCollection AddDeleteUnitFeature(this IServiceCollection services) => services.AddTransient<UnitsDeleteUnitService>();
}

#endregion
