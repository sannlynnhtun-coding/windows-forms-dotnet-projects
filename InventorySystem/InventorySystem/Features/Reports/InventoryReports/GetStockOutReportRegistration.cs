using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetStockOutReportRegistration
{
    public static IServiceCollection AddGetStockOutReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetStockOutReportService>();
}

#endregion
