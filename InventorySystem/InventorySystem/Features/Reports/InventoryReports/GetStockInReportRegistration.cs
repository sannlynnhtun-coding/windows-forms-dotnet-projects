using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetStockInReportRegistration
{
    public static IServiceCollection AddGetStockInReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetStockInReportService>();
}

#endregion
