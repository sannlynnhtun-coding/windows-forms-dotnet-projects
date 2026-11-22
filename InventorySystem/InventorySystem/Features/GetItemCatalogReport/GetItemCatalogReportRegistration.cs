using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetItemCatalogReport;

#region Related declarations

public static class GetItemCatalogReportRegistration
{
    public static IServiceCollection AddGetItemCatalogReportFeature(this IServiceCollection services) => services.AddTransient<GetItemCatalogReportService>();
}

#endregion
