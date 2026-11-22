using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetReturnedStockReport;

#region Related declarations

public static class GetReturnedStockReportRegistration
{
    public static IServiceCollection AddGetReturnedStockReportFeature(this IServiceCollection services) => services.AddTransient<GetReturnedStockReportService>();
}

#endregion
