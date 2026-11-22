using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Shared.CatalogLookups;

#region Related declarations

public static class GetProductCodesRegistration
{
    public static IServiceCollection AddGetProductCodesFeature(this IServiceCollection services) => services.AddTransient<CatalogLookupsGetProductCodesService>();
}

#endregion
