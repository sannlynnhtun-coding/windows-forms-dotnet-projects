using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.CatalogLookups;

#region Related declarations

public static class GetEstateLookupsRegistration
{
    public static IServiceCollection AddGetEstateLookupsFeature(this IServiceCollection services) => services.AddTransient<CatalogLookupsGetEstateLookupsService>();
}

#endregion
