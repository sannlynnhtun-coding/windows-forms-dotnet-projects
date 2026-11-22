using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetStockOutReport;

#region Related declarations

public static class GetStockOutReportRegistration
{
    public static IServiceCollection AddGetStockOutReportFeature(this IServiceCollection services) => services.AddTransient<GetStockOutReportService>();
}

#endregion
