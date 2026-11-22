using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetProductCatalogReportRegistration
{
    public static IServiceCollection AddGetProductCatalogReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetProductCatalogReportService>();
}

#endregion
