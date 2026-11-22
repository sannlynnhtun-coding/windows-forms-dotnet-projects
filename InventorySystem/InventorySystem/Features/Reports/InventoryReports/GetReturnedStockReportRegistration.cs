using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetReturnedStockReportRegistration
{
    public static IServiceCollection AddGetReturnedStockReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetReturnedStockReportService>();
}

#endregion
