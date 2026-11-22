using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.CatalogLookups;

#region Related declarations

public static class GetInvoiceItemRegistration
{
    public static IServiceCollection AddGetInvoiceItemFeature(this IServiceCollection services) => services.AddTransient<CatalogLookupsGetInvoiceItemService>();
}

#endregion
