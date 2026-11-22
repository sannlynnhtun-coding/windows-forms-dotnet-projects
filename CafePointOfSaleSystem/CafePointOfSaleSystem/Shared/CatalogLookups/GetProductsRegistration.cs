using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Shared.CatalogLookups;

#region Related declarations

public static class GetProductsRegistration
{
    public static IServiceCollection AddGetProductsFeature(this IServiceCollection services) => services

        .AddTransient<CatalogLookupsGetProductsService>();
}

#endregion
