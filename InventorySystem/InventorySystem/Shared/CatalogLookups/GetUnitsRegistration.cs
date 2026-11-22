using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Shared.CatalogLookups;

#region Related declarations

public static class GetUnitsRegistration
{
    public static IServiceCollection AddGetUnitsFeature(this IServiceCollection services) => services.AddTransient<CatalogLookupsGetUnitsService>();
}

#endregion
