using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetInventoryReportRegistration
{
    public static IServiceCollection AddGetInventoryReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetInventoryReportService>();
}

#endregion
