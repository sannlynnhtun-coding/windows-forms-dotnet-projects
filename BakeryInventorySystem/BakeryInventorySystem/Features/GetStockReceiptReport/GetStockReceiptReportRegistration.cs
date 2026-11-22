using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetStockReceiptReport;

#region Related declarations

public static class GetStockReceiptReportRegistration
{
    public static IServiceCollection AddGetStockReceiptReportFeature(this IServiceCollection services) => services.AddTransient<GetStockReceiptReportService>();
}

#endregion
