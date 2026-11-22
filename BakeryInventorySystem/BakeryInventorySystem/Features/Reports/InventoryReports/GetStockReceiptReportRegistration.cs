using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetStockReceiptReportRegistration
{
    public static IServiceCollection AddGetStockReceiptReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetStockReceiptReportService>();
}

#endregion
