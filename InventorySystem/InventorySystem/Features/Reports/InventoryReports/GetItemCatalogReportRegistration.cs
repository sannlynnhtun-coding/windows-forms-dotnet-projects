using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetItemCatalogReportRegistration
{
    public static IServiceCollection AddGetItemCatalogReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetItemCatalogReportService>();
}

#endregion
