using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Shared.CatalogLookups;

#region Related declarations

public static class GetCategoriesRegistration
{
    public static IServiceCollection AddGetCategoriesFeature(this IServiceCollection services) => services

        .AddTransient<CatalogLookupsGetCategoriesService>();
}

#endregion
