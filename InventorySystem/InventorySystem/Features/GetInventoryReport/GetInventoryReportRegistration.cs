using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetInventoryReport;

#region Related declarations

public static class GetInventoryReportRegistration
{
    public static IServiceCollection AddGetInventoryReportFeature(this IServiceCollection services) => services.AddTransient<GetInventoryReportService>();
}

#endregion
