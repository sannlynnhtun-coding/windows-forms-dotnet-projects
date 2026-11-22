using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Shared.CatalogLookups;

#region Related declarations

public static class GetProductDetailsRegistration
{
    public static IServiceCollection AddGetProductDetailsFeature(this IServiceCollection services) => services.AddTransient<CatalogLookupsGetProductDetailsService>();
}

#endregion
