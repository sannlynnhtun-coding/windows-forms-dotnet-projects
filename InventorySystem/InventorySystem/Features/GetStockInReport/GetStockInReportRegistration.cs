using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetStockInReport;

#region Related declarations

public static class GetStockInReportRegistration
{
    public static IServiceCollection AddGetStockInReportFeature(this IServiceCollection services) => services.AddTransient<GetStockInReportService>();
}

#endregion
