using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetProductCatalogReport;

#region Related declarations

public static class GetProductCatalogReportRegistration
{
    public static IServiceCollection AddGetProductCatalogReportFeature(this IServiceCollection services) => services.AddTransient<GetProductCatalogReportService>();
}

#endregion
